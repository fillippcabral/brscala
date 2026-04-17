using Branef.BRPlantao.SharedKernel.Enums;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Auths.Requests;

public record BaseAuthRequest
{
    [JsonIgnore]
    public ApplicationTypeEnum ApplicationType { get; private set; }

    public void SetApplicationType(ApplicationTypeEnum applicationType) => ApplicationType = applicationType;
}
