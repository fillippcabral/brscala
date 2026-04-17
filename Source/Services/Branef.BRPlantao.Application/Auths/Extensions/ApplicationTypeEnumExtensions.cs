using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Application.Auths.Extensions;

public static class ApplicationTypeEnumExtensions
{
    public static UserTypeEnum ToUserTypeEnum(this ApplicationTypeEnum applicationType) =>
        applicationType switch
        {
            ApplicationTypeEnum.BackOffice => UserTypeEnum.BackOffice,
            ApplicationTypeEnum.Institution => UserTypeEnum.Institution,
            ApplicationTypeEnum.Doctor => UserTypeEnum.Doctor,
            _ => throw new BusinessException("ToUserTypeEnum", $"Tipo de aplicação inválido: {applicationType}")
        };
}
