namespace Branef.BRPlantao.SharedKernel.Attributes;

/// <summary>
/// Marca entidades de domínio que contêm dados pessoais (PII/LGPD).
/// Quando aplicado a uma classe, o NHibernate interceptor captura automaticamente
/// operações de escrita (INSERT, UPDATE, DELETE) na tabela AuditLogs.AuditLog.
/// Quando aplicado a uma propriedade, o valor é mascarado na serialização do log de auditoria.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public class SensitiveDataAttribute : Attribute
{
}
