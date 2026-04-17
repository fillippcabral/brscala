using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Conecti.Cqrs.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

public sealed class SnsEventBus : IEventBus
{
    private readonly IAmazonSimpleNotificationService _sns;
    private readonly ILogger<SnsEventBus> _logger;
    private readonly string _defaultTopicArn;
    private readonly bool _forceFifo;
    private readonly bool _awsEnabled;

    public SnsEventBus(
        IAmazonSimpleNotificationService sns,
        ILogger<SnsEventBus> logger,
        IConfiguration cfg)
    {
        _sns = sns;
        _logger = logger;

        _awsEnabled = bool.TryParse(cfg["AWS:Enabled"], out var enabled) && enabled;

        _defaultTopicArn = cfg["AWS:EventBus:TopicArn"]
            ?? string.Empty;

        _forceFifo = _defaultTopicArn.EndsWith(".fifo", StringComparison.OrdinalIgnoreCase);
    }

    async Task IEventBus.PublishAsync<T>(T eventMessage, string topicOrQueue)
    {
        if (eventMessage is null) throw new ArgumentNullException(nameof(eventMessage));

        if (!_awsEnabled)
        {
            _logger.LogWarning("AWS EventBus desativado. Evento {EventType} não publicado.", typeof(T).Name);
            return;
        }

        var targetArn = string.IsNullOrWhiteSpace(topicOrQueue)
            ? _defaultTopicArn
            : topicOrQueue;

        if (string.IsNullOrWhiteSpace(targetArn))
        {
            _logger.LogError("Nenhum TopicArn configurado para o EventBus AWS.");
            return;
        }

        var json = JsonSerializer.Serialize(eventMessage);

        var req = new PublishRequest
        {
            TopicArn = targetArn,
            Message = json,
            MessageAttributes = new Dictionary<string, MessageAttributeValue>()
        };

        AddAttr(req, "eventType", typeof(T).Name);

        if (eventMessage is IIntegrationEvent ie)
        {
            AddAttr(req, "aggregateType", ie.AggregateType);
            AddAttr(req, "aggregateId", ie.AggregateId);
        }

        var isFifo = targetArn.EndsWith(".fifo", StringComparison.OrdinalIgnoreCase) || _forceFifo;
        if (isFifo)
        {
            string groupId = (eventMessage as IIntegrationEvent) != null
                ? $"{((IIntegrationEvent)eventMessage).AggregateType}:{((IIntegrationEvent)eventMessage).AggregateId}"
                : "default";

            string dedupId = (eventMessage as IIntegrationEvent)?.EventId ?? Guid.NewGuid().ToString("N");

            req.MessageGroupId = groupId;
            req.MessageDeduplicationId = dedupId;
        }

        await _sns.PublishAsync(req);

        _logger.LogDebug("SNS Published {EventType} to {Topic} (attrs={Count})",
            typeof(T).Name, targetArn, req.MessageAttributes.Count);
    }

    private static void AddAttr(PublishRequest r, string key, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        r.MessageAttributes ??= new Dictionary<string, MessageAttributeValue>();
        r.MessageAttributes[key] = new MessageAttributeValue
        {
            DataType = "String",
            StringValue = value
        };
    }

    public void AddObserver(IEventObserver _) { }
    public void Dispose() { }
    public void Start() { }
    public bool HasRegistered<T>() where T : class, IEvent => false;
    public void Register<T>(IEventHandler<T> _, string __ = null) where T : class, IEvent { }
    public void Unregister<T>(IEventHandler<T> _, string __ = null) where T : class, IEvent { }
}
