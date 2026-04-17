using Branef.BRPlantao.Application.Auths.Commands;
using Branef.BRPlantao.Application.Auths.Responses;
using Branef.BRPlantao.SharedKernel.Utils;

namespace Branef.BRPlantao.Application.Auths.Extensions;

public static class LoginUserResponseExtension
{
    public static LoginUserResponse MapResponse(this LoginUserCommand command)
    {
        var response = new LoginUserResponse
        {
            User = new AuthUserResponse
            {
                Id = command.Id,
                Email = command.Email,
                Name = command.Name,
                Active = command.Active,
                UserType = command.UserType,
                UserTypeDescription = command.UserType.GetDescription(),
                IsFirstAccess = command.IsFirstAccess,
                EmailVerified = command.EmailVerified,
                ProfilePictureUrl = command.ProfilePictureUrl
            },
            Tokens = new AuthTokensResponse
            {
                AccessToken = command.AccessToken,
                RefreshToken = command.RefreshToken,
                ExpiresIn = command.ExpiresIn,
            },
            SesssionId = command.SessionId,
        };

        return response;
    }
}