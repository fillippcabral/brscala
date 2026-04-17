using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;
using Microsoft.CodeAnalysis;

namespace Branef.BRPlantao.Domain.Institutions.Entities;

public class Group : IEntity<Guid>
{
    public Group()
    {
        Id = Guid.NewGuid();
        CreatedOn = UpdatedOn = DateTime.UtcNow;
        Members = [];

    }

    public Group(Guid institutionId, string name, GroupTypeEnum type, Guid? sectorId, int? specialtyId, string? description = null) : this()
    {
        InstitutionId = institutionId;
        Name = name;
        Type = type;
        SectorId = sectorId;
        Description = description;
        AssignSpecialty(specialtyId);
    }

    public Guid Id { get; protected set; }
    public string Name { get; protected set; }
    public string? Description { get; protected set; }
    public Guid InstitutionId { get; protected set; }
    public int? SpecialtyId { get; protected set; }
    public Guid? SectorId { get; protected set; }
    public GroupTypeEnum Type { get; set; }
    public DateTime CreatedOn { get; protected set; }
    public DateTime UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }
    public ICollection<GroupMember> Members { get; protected set; }

    public void Update(string name, GroupTypeEnum type, IList<Guid> doctorAffiliationIds, string? description, int? specialtyId, Guid? sectorId)
    {
        Name = name;
        Description = description;
        UpdatedOn = DateTime.UtcNow;
        SectorId = sectorId;
        Type = type;

        UpdateMembers(doctorAffiliationIds);
        AssignSpecialty(specialtyId);
    }

    public void AssignSpecialty(int? specialtyId)
    {
        if (Type == GroupTypeEnum.Specialist && specialtyId is null)
            throw new BusinessException("AssignSpecialty", "Especialidade é obrigatória para grupos especialistas.");

        if (Type == GroupTypeEnum.Generalist && specialtyId is not null)
            throw new BusinessException("AssignSpecialty", "Generalistas não podem ter especialidade.");

        SpecialtyId = specialtyId;
    }

    public void Remove() => DeletedOn = DateTime.UtcNow;

    public void AddMember(Guid doctorAffiliationId)
    {
        if (Members.Any(m => m.DoctorAffiliationId == doctorAffiliationId))
            throw new BusinessException(nameof(Group), "O médico já é membro deste grupo.");

        var member = new GroupMember(Id, doctorAffiliationId);

        Members.Add(member);

        UpdatedOn = DateTime.UtcNow;
    }

    public void UpdateMembers(IList<Guid> doctorAffiliationIds)
    {
        Members.Clear();

        foreach (var doctorAffiliationId in doctorAffiliationIds)
        {
            AddMember(doctorAffiliationId);
        }
    }

    public GroupMember GetMemberByIdOrThrow(Guid doctorAffiliationId)
    {
        return Members.FirstOrDefault(gm => gm.DoctorAffiliationId == doctorAffiliationId && gm.DeletedOn == null)
            ?? throw new NotFoundException("GetMemberOrThrow", "Membro não encontrado.");
    }
}