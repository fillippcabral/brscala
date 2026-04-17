using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.DutyAnnouncements;

public class DutyAnnouncementMap : ClassMap<DutyAnnouncement>
{
    public DutyAnnouncementMap()
    {
        Schema("Duties");

        Id(x => x.Id).GeneratedBy.Assigned();

        Map(x => x.InstitutionId).Not.Nullable();
        Map(x => x.SectorId).Not.Nullable();
        Map(x => x.DutyId).Not.Nullable();

        Map(x => x.Status)
           .CustomType<EnumStringType<DutyAnnouncementStatusEnum>>()
           .Length(100)
           .Not.Nullable();

        Map(x => x.AnnouncementTargetType)
           .CustomType<EnumStringType<DutyAnnouncementTargetTypeEnum>>()
           .Length(100)
           .Not.Nullable();

        Map(x => x.IsExchange).Not.Nullable();
        Map(x => x.DutyExecutionDate).Not.Nullable();
        Map(x => x.ClosesOn).Not.Nullable();
        Map(x => x.IsPaused).Not.Nullable();
        Map(x => x.Description).Nullable();
        Map(x => x.AnnouncerUserDoctorId).Nullable();
        Map(x => x.TargetUserDoctorId).Nullable();

        Map(x => x.TargetDoctorStatus)
           .CustomType<EnumStringType<TargetDoctorStatusEnum>>()
           .Length(100)
           .Nullable();

        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Nullable();
        Map(x => x.DeletedOn).Nullable();

        HasMany(x => x.TargetGroups)
            .BatchSize(100)
            .Cascade.AllDeleteOrphan()
            .KeyColumn("DutyAnnouncementId");

        HasMany(x => x.Applications)
            .BatchSize(100)
            .Cascade.AllDeleteOrphan()
            .KeyColumn("DutyAnnouncementId");
    }
}