namespace Branef.BRPlantao.SharedKernel.Attributes;

/// <summary>
/// Marca query handlers que acessam dados sensíveis (PII/LGPD).
/// O AuditDataAccessWrapper envolve automaticamente o handler e registra
/// o acesso na tabela AuditLogs.AuditDataAccess após a execução da query.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class AuditDataAccessAttribute : Attribute
{
    public AuditDataAccessAttribute(string entityName, string entityIdProperty = "Id")
    {
        EntityName = entityName;
        EntityIdProperty = entityIdProperty;
    }

    public string EntityName { get; }
    public string EntityIdProperty { get; }
}
