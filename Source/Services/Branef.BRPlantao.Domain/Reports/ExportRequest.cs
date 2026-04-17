using Branef.BRPlantao.Domain.Reports.Enums;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Reports;

public class ExportRequest : AggregateRoot<Guid>
{

    public ExportRequest() { }

    public ExportRequest(Guid? institutionId, string queryTypeName, string queryParametersJson, string requestUserAuthenticatorId, ExportReportTypeEnum reportType)
    {
        Id = Guid.NewGuid();
        InstitutionId = institutionId;
        QueryTypeName = queryTypeName;
        QueryParametersJson = queryParametersJson;
        Status = ExportRequestStatus.Pending;
        ReportType = reportType;
        RequestUserAuthenticatorId = requestUserAuthenticatorId;
        RequestedOn = DateTime.Now;
    }

    public Guid? InstitutionId { get; protected set; }
    public string QueryTypeName { get; protected set; }
    public string QueryParametersJson { get; protected set; }
    public ExportRequestStatus Status { get; protected set; }
    public ExportReportTypeEnum ReportType { get; protected set; }
    public string? FileUrl { get; protected set; }
    public string? FileName { get; protected set; }
    public string? ErrorMessage { get; protected set; }
    public string RequestUserAuthenticatorId { get; protected set; }
    public DateTime RequestedOn { get; protected set; }
    public DateTime? ProcessingStartedOn { get; protected set; }
    public DateTime? CompletedOn { get; protected set; }

    public void MarkAsProcessing()
    {
        Status = ExportRequestStatus.Processing;
        ProcessingStartedOn = DateTime.Now;
    }

    public void MarkAsCompleted(string fileUrl, string fileName)
    {
        Status = ExportRequestStatus.Completed;
        FileUrl = fileUrl;
        FileName = fileName;
        CompletedOn = DateTime.Now;
    }

    public void MarkAsFailed(string errorMessage)
    {
        Status = ExportRequestStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedOn = DateTime.Now;
    }

    public void ResetToPending()
    {
        Status = ExportRequestStatus.Pending;
        ErrorMessage = null;
        ProcessingStartedOn = null;
        CompletedOn = null;
    }
}
