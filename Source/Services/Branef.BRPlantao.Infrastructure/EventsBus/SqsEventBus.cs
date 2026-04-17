using Amazon.SQS;
using Amazon.SQS.Model;
using Branef.BRPlantao.SharedKernel.Configurations;
using Conecti.Cqrs.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Infrastructure.EventsBus
{
    public class SqsEventBus : IEventBus, IDisposable
    {
        private readonly IAmazonSQS _sqs;
        private readonly ILogger<SqsEventBus> _logger;
        private readonly string _queueUrl;
        private readonly SqsConsumerOptions _opts;
        private readonly CancellationTokenSource _cts = new();
        private Task _loop;
        private readonly ConcurrentDictionary<string, (Type EventType, ConcurrentBag<object> Handlers)> _subs = new();
        private string _dlqUrl;

        public SqsEventBus(IAmazonSQS sqs, ILogger<SqsEventBus> logger, IConfiguration cfg, IOptions<SqsConsumerOptions> opts)
        {
            _sqs = sqs;
            _logger = logger;
            _opts = opts.Value ?? new SqsConsumerOptions();
            _queueUrl = cfg["AWS:EventBusQueue:WebSocketQueueUrl"] ?? throw new InvalidOperationException("AWS:EventBusQueue:WebSocketQueueUrl não configurado.");
        }

        public void Start()
        {
            if (_loop != null) return;
            _loop = Task.Run(ConsumeLoopAsync);
        }

        public void Dispose()
        {
            _cts.Cancel();
            try { _loop?.Wait(TimeSpan.FromSeconds(5)); } catch { /* ignore */ }
            _cts.Dispose();
        }

        private async Task EnsureDlqUrlAsync(CancellationToken ct)
        {
            if (_dlqUrl != null) return;

            var attrs = await _sqs.GetQueueAttributesAsync(new GetQueueAttributesRequest
            {
                QueueUrl = _queueUrl,
                AttributeNames = new List<string> { "RedrivePolicy", "QueueArn" }
            }, ct);

            if (!attrs.Attributes.TryGetValue("RedrivePolicy", out var redrive) || string.IsNullOrWhiteSpace(redrive))
                return;

            try
            {
                using var doc = JsonDocument.Parse(redrive);
                if (!doc.RootElement.TryGetProperty("deadLetterTargetArn", out var p)) return;
                var dlqArn = p.GetString();
                if (string.IsNullOrWhiteSpace(dlqArn)) return;

                var parts = dlqArn.Split(':'); 
                if (parts.Length >= 6)
                {
                    var region = parts[3];
                    var account = parts[4];
                    var name = parts[5];
                    _dlqUrl = $"https://sqs.{region}.amazonaws.com/{account}/{name}";
                    _logger.LogInformation("DLQ detectada: {DlqUrl}", _dlqUrl);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao interpretar RedrivePolicy.");
            }
        }

        private async Task ConsumeLoopAsync()
        {
            var ct = _cts.Token;
            _logger.LogInformation("EventBusSqs iniciado. Queue={Queue}", _queueUrl);

            await EnsureDlqUrlAsync(ct);

            while (!ct.IsCancellationRequested)
            {
                ReceiveMessageResponse resp;
                try
                {
                    resp = await _sqs.ReceiveMessageAsync(new ReceiveMessageRequest
                    {
                        QueueUrl = _queueUrl,
                        MaxNumberOfMessages = 10,
                        WaitTimeSeconds = 5,   // long polling
                        VisibilityTimeout = 30, // tempo para processar
                        MessageAttributeNames = new() { "All" },
                        AttributeNames = new() { "All" } // para ApproximateReceiveCount
                    }, ct);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro recebendo mensagens do SQS.");
                    await Task.Delay(2000, ct);
                    continue;
                }

                if (resp.Messages == null || resp.Messages.Count == 0) continue;

                foreach (var msg in resp.Messages)
                {
                    var receipt = msg.ReceiptHandle;
                    var receiveCount = GetReceiveCount(msg);
                    var eventTypeName = (string)null;

                    try
                    {
                        var (payloadJson, evtType) = ExtractPayloadAndEventType(msg);
                        eventTypeName = evtType;

                        if (evtType == null)
                        {
                            _logger.LogWarning("Mensagem sem eventType. Body={Body}", Trunc(msg.Body, 400));
                            await DeleteAsync(receipt, ct);
                            continue;
                        }

                        if (!_subs.TryGetValue(evtType, out var sub))
                        {
                            _logger.LogInformation("Sem handler para {EventType}. Deletando.", evtType);
                            await DeleteAsync(receipt, ct);
                            continue;
                        }

                        var evt = JsonSerializer.Deserialize(payloadJson, sub.EventType, JsonOptions());
                        if (evt is null)
                            throw new PermanentEventException($"Falha de desserialização para {evtType}.");

                        foreach (var handler in sub.Handlers)
                        {
                            var mi = handler.GetType().GetMethod("HandleAsync", new[] { sub.EventType });
                            if (mi == null)
                                throw new PermanentEventException($"Handler {handler.GetType().Name} sem HandleAsync({sub.EventType}).");

                            var task = (Task)mi.Invoke(handler, new[] { evt });
                            if (task != null) await task.ConfigureAwait(false);
                        }

                        await DeleteAsync(receipt, ct);
                    }
                    catch (Exception ex) when (IsTransient(ex))
                    {
                        var delay = ComputeBackoffSeconds(receiveCount, _opts.InitialBackoffSeconds, _opts.MaxBackoffSeconds);
                        _logger.LogWarning(ex, "Erro TRANSIENTE em {EventType} (tentativa {Receive}). Backoff={Delay}s",
                            eventTypeName ?? "?", receiveCount, delay);

                        await ChangeVisibilityAsync(receipt, delay, ct);

                        if (receiveCount >= _opts.MaxTransientAttempts && _dlqUrl != null)
                        {
                            _logger.LogWarning("MaxTransientAttempts atingido. Enviando para DLQ.");
                            await SendToDlqAsync(msg, "max_transient_attempts", ex.Message, ct);
                            await DeleteAsync(receipt, ct);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erro PERMANENTE em {EventType}.", eventTypeName ?? "?");

                        if (_opts.ImmediateDlqOnPermanentErrors && _dlqUrl != null)
                        {
                            await SendToDlqAsync(msg, "permanent_error", ex.Message, ct);
                            await DeleteAsync(receipt, ct);
                        }
                        else
                        {
                            await ChangeVisibilityAsync(receipt, _opts.InitialBackoffSeconds, ct);
                        }
                    }
                }
            }
        }


        private int GetReceiveCount(Message msg)
        {
            if (msg.Attributes != null &&
                msg.Attributes.TryGetValue("ApproximateReceiveCount", out var s) &&
                int.TryParse(s, out var n)) return n;
            return 1;
        }

        private async Task DeleteAsync(string receiptHandle, CancellationToken ct) =>
            await _sqs.DeleteMessageAsync(_queueUrl, receiptHandle, ct);

        private async Task ChangeVisibilityAsync(string receiptHandle, int seconds, CancellationToken ct)
        {
            seconds = Math.Clamp(seconds, 0, 12 * 60 * 60); // máx 12h
            await _sqs.ChangeMessageVisibilityAsync(_queueUrl, receiptHandle, seconds, ct);
        }

        private async Task SendToDlqAsync(Message msg, string reason, string error, CancellationToken ct)
        {
            if (_dlqUrl == null) return;

            var attrs = new Dictionary<string, MessageAttributeValue>(msg.MessageAttributes ?? new());
            attrs["dead-letter-reason"] = new MessageAttributeValue { DataType = "String", StringValue = reason };
            if (!string.IsNullOrWhiteSpace(error))
                attrs["dead-letter-error"] = new MessageAttributeValue { DataType = "String", StringValue = Trunc(error, 240) };

            await _sqs.SendMessageAsync(new SendMessageRequest
            {
                QueueUrl = _dlqUrl,
                MessageBody = msg.Body,
                MessageAttributes = attrs,
                MessageGroupId = msg.Attributes.TryGetValue("MessageGroupId", out var g) ? g : "default",
                MessageDeduplicationId = Guid.NewGuid().ToString("N")
            }, ct);
        }

        private static (string PayloadJson, string EventTypeName) ExtractPayloadAndEventType(Message msg)
        {
            try
            {
                var env = JsonSerializer.Deserialize<SnsEnvelope>(msg.Body, JsonOptions());
                if (env?.Type?.Equals("Notification", StringComparison.OrdinalIgnoreCase) == true && env.Message is not null)
                {
                    string evtType = null;
                    if (env.MessageAttributes != null &&
                        env.MessageAttributes.TryGetValue("eventType", out var attr) &&
                        !string.IsNullOrWhiteSpace(attr?.Value))
                        evtType = attr.Value;

                    return (env.Message, evtType);
                }
            }
            catch {}

            if (msg.MessageAttributes != null &&
                msg.MessageAttributes.TryGetValue("eventType", out var sqsAttr) &&
                !string.IsNullOrWhiteSpace(sqsAttr.StringValue))
            {
                return (msg.Body, sqsAttr.StringValue);
            }

            try
            {
                using var doc = JsonDocument.Parse(msg.Body);
                if (doc.RootElement.TryGetProperty("eventType", out var p) && p.ValueKind == JsonValueKind.String)
                    return (msg.Body, p.GetString());
            }
            catch { }

            return (msg.Body, null);
        }

        private static JsonSerializerOptions JsonOptions() => new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private static string Trunc(string s, int n) => s.Length <= n ? s : s[..n] + "...";

        private static int ComputeBackoffSeconds(int receiveCount, int initial, int max)
        {
            var pow = Math.Pow(2, Math.Max(0, receiveCount - 1));
            var seconds = (int)Math.Round(initial * pow, MidpointRounding.AwayFromZero);
            return Math.Min(seconds, max);
        }

        private static bool IsTransient(Exception ex)
        {
            return ex is HttpRequestException
                || ex is TaskCanceledException
                || ex is TimeoutException
                || ex is IOException;
        }

        public void Register<T>(IEventHandler<T> handler, string topicOrQueue = null) where T : class, IEvent
        {
            var key = typeof(T).Name;
            var tuple = _subs.GetOrAdd(key, _ => (typeof(T), new ConcurrentBag<object>()));
            if (tuple.EventType != typeof(T))
                throw new InvalidOperationException($"Tipos conflitantes para {key}: {tuple.EventType} vs {typeof(T)}.");
            tuple.Handlers.Add(handler);
        }

        public void Unregister<T>(IEventHandler<T> handler, string topicOrQueue = null) where T : class, IEvent { }

        public Task PublishAsync<T>(T eventMessage, string topicOrQueue = null) where T : class, IEvent
            => throw new NotSupportedException("EventBusSqs é apenas para consumo.");

        public void AddObserver(IEventObserver observer) { }
        public bool HasRegistered<T>() where T : class, IEvent => _subs.ContainsKey(typeof(T).Name);
    }

    file sealed class SnsEnvelope
    {
        public string Type { get; set; }
        public string Message { get; set; }
        public Dictionary<string, SnsAttr> MessageAttributes { get; set; }
    }
    file sealed class SnsAttr
    {
        public string Type { get; set; }
        [JsonPropertyName("Value")] public string Value { get; set; }
    }

    file sealed class PermanentEventException : Exception
    {
        public PermanentEventException(string message) : base(message) { }
    }
}