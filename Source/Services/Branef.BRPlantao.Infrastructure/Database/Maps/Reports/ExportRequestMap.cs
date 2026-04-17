using Branef.BRPlantao.Domain.Reports;
using Branef.BRPlantao.Domain.Reports.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Reports;

public class ExportRequestMap : ClassMap<ExportRequest>
{
    public ExportRequestMap()
    {
        Schema("Reports");
        Table("ExportRequest");

        Id(x => x.Id).GeneratedBy.Assigned();

        Map(x => x.InstitutionId).Nullable();
        Map(x => x.QueryTypeName).Length(200).Not.Nullable();
        Map(x => x.QueryParametersJson).CustomSqlType("nvarchar(max)").Not.Nullable();
        Map(x => x.Status).CustomType<EnumStringType<ExportRequestStatus>>().Length(50).Not.Nullable();
        Map(x => x.ReportType).CustomType<EnumStringType<ExportReportTypeEnum>>().Length(50).Not.Nullable();
        Map(x => x.FileUrl).Length(2048).Nullable();
        Map(x => x.FileName).Length(500).Nullable();
        Map(x => x.ErrorMessage).Length(2048).Nullable();
        Map(x => x.RequestUserAuthenticatorId).Length(50).Not.Nullable();
        Map(x => x.RequestedOn).Not.Nullable();
        Map(x => x.ProcessingStartedOn).Nullable();
        Map(x => x.CompletedOn).Nullable();
    }
}
