using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Logs;

public class AuditLogInternal : IEntity<Guid>
{
    public AuditLogInternal()
    {
        CreatedOn = DateTime.Now;
    }

    public AuditLogInternal(string userId, ApplicationTypeEnum applicationType, string method, string route, string ipAddress, DateTime createdOn, int statusCode) : this()
    {
        Id = Guid.NewGuid();
        CreatedOn = DateTime.Now;

        UserAutenticatorId = userId;
        ApplicationType = applicationType;
        Method = method;
        Route = route;
        IpAddress = ipAddress;
        CreatedOn = createdOn;
        StatusCode = statusCode;
    }

    public Guid Id { get; set; }
    public ApplicationTypeEnum ApplicationType { get; private set; }
    public string UserAutenticatorId { get; set; }
    public string Method { get; set; }
    public string Route { get; set; }
    public string IpAddress { get; set; }
    public int StatusCode { get; set; }
    public DateTime CreatedOn { get; set; }
}
