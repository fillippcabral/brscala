using Newtonsoft.Json;
using System.Text.Json;

namespace Branef.BRPlantao.SharedKernel.Utils;

public static class JsonSerializerUtils
{
    public static string SerializeEntity(object entity)
    {
        return JsonConvert.SerializeObject(entity, new JsonSerializerSettings
        {
            ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Include,
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        });
    }
    public static T DeserializeEntity<T>(string json) =>
        JsonConvert.DeserializeObject<T>(json, new JsonSerializerSettings
        {
            ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
        });

    public static object DeserializeJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.Clone();
        }

        catch { return null; }
    }
}
