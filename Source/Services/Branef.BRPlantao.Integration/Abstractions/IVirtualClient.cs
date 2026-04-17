using Flurl.Http;

namespace Branef.BRPlantao.Integration.Abstractions;

public interface IVirtualClient
{
    void AddHeaders(IDictionary<string, string> headers);

    void AddHeader(string key, string value);

    void RemoveHeader(string key);

    Task<T> GetAsync<T>(string path, object? query = null);

    Task DeleteAsync(string path);

    Task<T> PostAsync<T>(string path, HttpContent content);

    Task<T> PostAsync<T>(string path, object? body = null, IDictionary<string, string>? headers = null);

    Task<T> PutAsync<T>(string path, object? body = null, IDictionary<string, string>? headers = null);

    Task HandleBeforeCallAsync(FlurlCall call);

    Task CustomErrorHandlerAsync(FlurlCall call);
}
