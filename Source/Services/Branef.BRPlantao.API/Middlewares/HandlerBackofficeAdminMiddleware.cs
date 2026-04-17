using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Exceptions;

namespace Branef.BRPlantao.API.Middlewares;

public class HandlerBackofficeAdminMiddleware(IUserRepository userRepository) : IMiddleware
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var method = context.Request.Method.ToUpper();
        var isWriteMethod = method is "POST" or "PUT" or "PATCH";

        var isAuthRoute = context.Request.Path.StartsWithSegments("/auth") ||
                          context.Request.Path.Value?.Contains("/auth/") == true;

        if (isWriteMethod && !isAuthRoute)
        {
            var authenticatorId = KeycloakJwtHelper.GetCurrentUserId();

            if (string.IsNullOrEmpty(authenticatorId))
                throw new AcessDenniedException("HandlerBackofficeAdminMiddleware", "Usuário não autenticado.");

            var user = await _userRepository.GetUserByAutenticatorId(authenticatorId);

            if (user is UserBackoffice backofficeUser)
            {
                if (!backofficeUser.IsAdmin)
                    throw new AcessDenniedException("HandlerBackofficeAdminMiddleware", "Usuário não tem permissão para executar esta ação.");
            }
        }

        await next(context);
    }
}