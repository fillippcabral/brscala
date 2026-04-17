namespace Branef.BRPlantao.SharedKernel.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class AuditLogAttribute : Attribute
{
    public AuditLogAttribute(
        string description,
        string entityName,
        string eventName,
        string key,
        params string[] keyFields)
    {
        Description = description;
        EventName = eventName;
        EntityName = entityName;
        KeyFields = keyFields;
        Key = key;
    }

    public string Description { get; set; }
    public string Message { get; set; }
    public string EntityName { get; set; }
    public string EventName { get; set; }
    public string Key { get; set; }
    public string ApplicationType { get; set; }
    public string[] KeyFields { get; set; }
}
