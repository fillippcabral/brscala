using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Institutions;

public class Institution : AggregateRoot<Guid>
{
    public Institution()
    {
        CreatedOn = UpdatedOn = DateTime.UtcNow;
    }

    public Institution(ManagementTypeEnum managementType, string name) : this()
    {
        Id = Guid.NewGuid();
        ManagementType = managementType;
        Name = name;
    }

    public string Name { get; protected set; }
    public ManagementTypeEnum ManagementType { get; protected set; }
    public bool Active { get; protected set; }
    public int? StateId { get; protected set; }
    public int? CityId { get; protected set; }
    public string? Zipcode { get; protected set; }
    public string? Street { get; protected set; }
    public string? Neighborhood { get; protected set; }
    public string? Complement { get; protected set; }
    public int? Number { get; protected set; }
    public ICollection<Member> Members { get; protected set; } = [];
    public ICollection<Sector> Sectors { get; protected set; } = [];
    public ICollection<Group> Groups { get; protected set; } = [];
    public ICollection<Shift> Shifts { get; protected set; } = [];
    public DateTime CreatedOn { get; protected set; }
    public DateTime UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }

    public void Update(string name)
    {
        Name = name;
        UpdatedOn = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Active = false;
        UpdatedOn = DateTime.UtcNow;
    }

    public void Activate()
    {
        Active = true;
        UpdatedOn = DateTime.UtcNow;
    }

    public void Remove()
        => DeletedOn = DateTime.UtcNow;

    public void AddMember(Member Member)
    {
        Members.Add(Member);
        UpdatedOn = DateTime.UtcNow;
    }

    public void UpdateAddress(
        int? stateId,
        int? cityId,
        string? zipCode,
        string? street,
        string? neighborhood,
        int? number,
        string? complement)
    {
        StateId = stateId;
        CityId = cityId;
        Zipcode = zipCode;
        Street = street;
        Neighborhood = neighborhood;
        Complement = complement;
        Number = number;
        UpdatedOn = DateTime.UtcNow;
    }

    #region [ Sectors ]

    public Sector CreateSector(string name, int specialtyId, bool isCriticalCare)
    {
        var sector = new Sector(Id, name, specialtyId, isCriticalCare);
        Sectors.Add(sector);
        return sector;
    }

    public void RemoveSector(Guid sectorId)
    {
        var sector = GetSectorByIdOrThrow(sectorId);
        sector.Remove();
    }

    public Sector GetSectorByIdOrThrow(Guid sectorId)
        => Sectors.FirstOrDefault(u => u.Id == sectorId) ?? throw new NotFoundException("GetSectorByIdOrThrow", "Setor não encontrado nesta instituição.");

    #endregion

    #region [ Groups ]
    public Group CreateGroup(string name, GroupTypeEnum type, IList<Guid> doctorAffiliationIds, string? description, int? specialtyId, Guid? sectorId)
    {
        var group = new Group(Id, name, type, sectorId, specialtyId, description);

        foreach (var doctorAffiliationId in doctorAffiliationIds)
        {
            group.AddMember(doctorAffiliationId);
        }

        Groups.Add(group);
        return group;
    }

    public void RemoveGroup(Guid groupId)
    {
        var group = GetGroupByIdOrThrow(groupId);
        group.Remove();
    }

    public Group GetGroupByIdOrThrow(Guid groupId)
        => Groups.FirstOrDefault(g => g.Id == groupId && g.DeletedOn == null)
            ?? throw new NotFoundException("GetGroupByIdOrThrow", "Grupo não encontrado nesta instituição.");

    #endregion

    #region [ Shifts ]

    public Shift CreateShift(string name, TimeSpan startTime, TimeSpan endTime, string colorHex)
    {
        var shift = new Shift(Id, name, startTime, endTime, colorHex);

        Shifts.Add(shift);
        return shift;
    }

    public void RemoveShift(Guid shiftId)
    {
        var shift = GetShiftIdOrThrow(shiftId);
        shift.Remove();
    }

    public Shift GetShiftIdOrThrow(Guid shiftId)
        => Shifts.FirstOrDefault(s => s.Id == shiftId) ?? throw new NotFoundException("GetShiftIdOrThrow", "Turno não encontrado nesta instituição.");

    protected void CreateDefaultShifts()
    {
        CreateShift("SD", new TimeSpan(7, 0, 0), new TimeSpan(19, 0, 0), "#D9EECB");        
        CreateShift("SN", new TimeSpan(19, 0, 0), new TimeSpan(7, 0, 0), "#A5D8FF");
        CreateShift("Manhã", new TimeSpan(7, 0, 0), new TimeSpan(13, 0, 0), "#FFE1A6");
        CreateShift("Tarde", new TimeSpan(13, 0, 0), new TimeSpan(19, 0, 0), "#FEDEF9");
    }

    #endregion
}