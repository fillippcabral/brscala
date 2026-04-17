using System.Text.Json.Serialization;

namespace Branef.BRPlantao.SharedKernel.Attributes;

/// <summary>
/// Interface para commands que precisam registrar o valor antigo da entidade no audit log.
/// Implemente esta interface em commands de UPDATE para capturar o estado da entidade antes da alteração.
/// </summary>
public interface IAuditableCommand
{
    /// <summary>
    /// JSON serializado da entidade antes da alteração.
    /// Este valor deve ser preenchido pelo command handler antes de modificar a entidade.
    /// </summary>
    [JsonIgnore]
    public string OldEntityJson { get; set; }
}
