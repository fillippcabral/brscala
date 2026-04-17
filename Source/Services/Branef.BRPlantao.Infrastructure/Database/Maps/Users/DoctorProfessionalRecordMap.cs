using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Users;

public class DoctorProfessionalRecordMap : ClassMap<DoctorProfessionalRecord>
{
    public DoctorProfessionalRecordMap()
    {
        Schema("Users");

        Id(x => x.Id).GeneratedBy.Assigned();

        Map(x => x.UserDoctorId).Not.Nullable();

        Map(x => x.Type)
           .CustomType<EnumStringType<ProfessionalRecordTypeEnum>>()
           .Length(50)
           .Not.Nullable();

        Map(x => x.Course).Not.Nullable();
        Map(x => x.EducationalInstitution).Not.Nullable();
        Map(x => x.RQE).Nullable();
        Map(x => x.IsCompleted).Not.Nullable();
        Map(x => x.ProfessionalRecordName).Nullable();
        Map(x => x.SpecialtyId).Nullable();
        Map(x => x.YearCompleted).Nullable();

        Map(x => x.ResidencyPeriod)
           .CustomType<EnumStringType<ResidencyPeriodEnum>>()
           .Length(50)
           .Nullable();

        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();
    }
}
