using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Commands;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Institutions.Commands;

[AuditLogAttribute(
description: "Instituição e responsável criados.",
entityName: EntityNameConst.INSTITUTION,
eventName: EventNameConst.CREATE,
key: nameof(CreateInstitutionCommand),
keyFields: nameof(Id))]
public class CreateInstitutionCommand : ICommand
{
    [JsonIgnore]
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CNPJ { get; set; } = string.Empty;
    public Guid? ParentInstitutionId { get; set; }
    public ManagementTypeEnum ManagementType { get; set; }
    public PublicBondEnum? PublicBond { get; set; }
    public CreateInstitutionResponsibleCommand? Responsible { get; set; }
    public CreateInstitutionAddressCommand? Address { get; set; }

    public void SetIdLog(Guid id) => Id = id;
}

public class CreateInstitutionResponsibleCommand
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? CPF { get; set; } = string.Empty;
}

public class CreateInstitutionAddressCommand
{
    public int? StateId { get; set; }
    public int? CityId { get; set; }
    public string? Zipcode { get; set; }
    public string? Street { get; set; }
    public string? Neighborhood { get; set; }
    public string? Complement { get; set; }
    public int? Number { get; set; }
}