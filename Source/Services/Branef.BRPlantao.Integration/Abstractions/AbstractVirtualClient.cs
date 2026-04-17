using Flurl.Http;
using Flurl.Http.Configuration;
using Newtonsoft.Json;
using ErrorEventArgs = Newtonsoft.Json.Serialization.ErrorEventArgs;

namespace Branef.BRPlantao.Integration.Abstractions;

public abstract class AbstractVirtualClient : IVirtualClient
{
    public readonly IFlurlClient _client;

    public AbstractVirtualClient(string? addressUrl)
    {
        _client = new FlurlClient(addressUrl).Configure(settings =>
        {
            settings.OnErrorAsync = CustomErrorHandlerAsync;
            settings.BeforeCallAsync = HandleBeforeCallAsync;
            settings.AllowedHttpStatusRange = "420-430";
            settings.Timeout = TimeSpan.FromSeconds(30);

            var jsonSettings = new JsonSerializerSettings
            { };

            settings.JsonSerializer = new NewtonsoftJsonSerializer(jsonSettings);
        });
    }

    public virtual void AddHeaders(IDictionary<string, string> headers)
    {
        foreach (var header in headers)
        {
            AddHeader(header.Key, header.Value);
        }
    }

    public virtual void AddHeader(string key, string value)
        => _client.WithHeader(key, value);

    public virtual void RemoveHeader(string key)
        => _client.WithHeader(key, default);

    public virtual async Task DeleteAsync(string path)
        => await _client.Request()
            .AppendPathSegments(path)
            .WithHeaders(_client.Headers)
            .DeleteAsync()
            .ConfigureAwait(false);

    public virtual async Task<T> GetAsync<T>(string path, object? query = null)
        => await _client.Request()
            .AppendPathSegments(path)
            .SetQueryParams(query)
            .WithHeaders(_client.Headers)
            .GetJsonAsync<T>()
            .ConfigureAwait(false);

    public virtual async Task<T> PutAsync<T>(string path, object? body = null, IDictionary<string, string>? headers = null)
    {
        var request = _client.Request()
               .AppendPathSegment(path)
               .WithHeaders(_client.Headers);

        if (headers is not null)
        {
            foreach (var header in headers)
            {
                request.WithHeader(header.Key, header.Value);
            }
        }

        return await request
            .PutJsonAsync(body)
            .ReceiveJson<T>()
            .ConfigureAwait(false);
    }

    public virtual async Task<T> PostAsync<T>(string path, object? body = null, IDictionary<string, string>? headers = null)
    {
        var request = _client.Request()
               .AppendPathSegment(path)
               .WithHeaders(_client.Headers);

        if (headers is not null)
        {
            foreach (var header in headers)
            {
                request.WithHeader(header.Key, header.Value);
            }
        }

        return await request
            .PostJsonAsync(body)
            .ReceiveJson<T>()
            .ConfigureAwait(false);
    }

    public virtual async Task<T> PostAsync<T>(string path, HttpContent content)
    => await _client.Request()
            .AppendPathSegment(path)
            .WithHeaders(_client.Headers)
            .PostAsync(content)
            .ReceiveJson<T>()
            .ConfigureAwait(false);

    public virtual Task HandleBeforeCallAsync(FlurlCall call)
        => Task.CompletedTask;

    public virtual Task CustomErrorHandlerAsync(FlurlCall call) 
        => Task.CompletedTask;

    public static void HandleDeserializationError(object sender, ErrorEventArgs errorArgs)
        => errorArgs.ErrorContext.Handled = true;
}
