using Branef.BRPlantao.Domain.Institutions.Entities;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions
{
    public class ShiftMap : ClassMap<Shift>
    {
        public ShiftMap()
        {
            Schema("Institutions"); 
            Id(x => x.Id).GeneratedBy.Assigned(); 
            Map(x => x.InstitutionId).Not.Nullable();
            Map(x => x.Name).Not.Nullable().Length(100);
            Map(x => x.ColorHex).Nullable().Length(7);

            Component(x => x.Hours, hours =>
            {
                hours.Map(h => h.Start)
                    .Column("StartTime")
                    .CustomType("TimeAsTimeSpan")
                    .Not.Nullable();

                hours.Map(h => h.End)
                    .Column("EndTime")
                    .CustomType("TimeAsTimeSpan")
                    .Not.Nullable();
            });

            Map(x => x.CreatedOn).Not.Nullable();
            Map(x => x.UpdatedOn).Not.Nullable();
            Map(x => x.DeletedOn).Nullable();

        }
    }
}