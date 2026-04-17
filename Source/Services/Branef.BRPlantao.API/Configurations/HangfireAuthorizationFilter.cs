using Hangfire.Dashboard;
using Microsoft.AspNetCore.Authentication;

namespace Branef.BRPlantao.API.Configurations;

/// <summary>
/// Filtro de autorização para o dashboard do Hangfire.
/// Garante que apenas usuários autenticados com o esquema "HangfireCookieScheme" possam acessar o dashboard.
/// </summary>
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    /// <summary>
    /// Determina se o usuário atual está autorizado a acessar o dashboard do Hangfire.
    /// </summary>
    /// <param name="context">O contexto do dashboard do Hangfire.</param>
    /// <returns>
    /// <c>true</c> se o usuário estiver autenticado com o esquema "HangfireCookieScheme"; caso contrário, <c>false</c>.
    /// </returns>
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        var auth = httpContext.AuthenticateAsync("HangfireCookieScheme").GetAwaiter().GetResult();
        return auth.Succeeded && auth.Principal?.Identity?.IsAuthenticated == true;
    }
}
