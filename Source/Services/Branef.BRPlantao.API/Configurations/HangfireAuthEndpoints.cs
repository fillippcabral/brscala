using Hangfire.Dashboard;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace Branef.BRPlantao.API.Configurations;

/// <summary>
/// Fornece métodos de extensão para mapear endpoints de autenticação personalizados e proteger rotas do painel Hangfire.
/// </summary>
public static class HangfireAuthEndpoints
{
    /// <summary>
    /// Mapeia os endpoints de autenticação personalizados para o painel do Hangfire.
    /// Inclui rotas para login, logout e tratamento de falha de autenticação.
    /// </summary>
    /// <param name="app">A instância de <see cref="IEndpointRouteBuilder"/> usada para mapear os endpoints.</param>
    public static void MapHangfireAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/login-hangfire", (string? error) =>
            Results.Content(GetLoginHtml(error), "text/html; charset=utf-8"));

        app.MapPost("/login-hangfire", async (HttpContext context, IConfiguration config) =>
        {
            var user = context.Request.Form["user"].ToString();
            var pass = context.Request.Form["pass"].ToString();

            if (user == config["Hangfire:User"] && pass == config["Hangfire:Pass"])
            {
                var claims = new List<Claim> { new(ClaimTypes.Name, user) };
                var identity = new ClaimsIdentity(claims, "HangfireCookieScheme");
                await context.SignInAsync("HangfireCookieScheme", new ClaimsPrincipal(identity));
                return Results.Redirect("hangfire");
            }

            return Results.Redirect("login-hangfire?error=auth_failed");
        });

        app.MapGet("/logout-hangfire", async (HttpContext context) =>
        {
            await context.SignOutAsync("HangfireCookieScheme");
            return Results.Redirect("login-hangfire");
        });
    }

    /// <summary>
    /// Middleware para proteger as rotas do Hangfire exigindo autenticação via cookie customizado.
    /// Redireciona para a tela de login se o usuário não estiver autenticado.
    /// </summary>
    /// <param name="app">A instância de <see cref="IApplicationBuilder"/> para configurar o pipeline.</param>
    public static void UseHangfireSafeRedirect(this IApplicationBuilder app)
    {
        app.Use(async (context, next) =>
        {
            var path = context.Request.Path.Value?.ToLower();

            if (path != null && path.StartsWith("/hangfire"))
            {
                var auth = await context.AuthenticateAsync("HangfireCookieScheme");

                if (!auth.Succeeded || auth.Principal?.Identity?.IsAuthenticated != true)
                {
                    context.Response.Redirect("login-hangfire");
                    return;
                }

                // Sobrescreve o User com o principal do cookie para que
                // HangfireAuthorizationFilter veja o usuário autenticado.
                // Necessário porque UseAuthentication() resolve o scheme padrão
                // (JWT Bearer) e deixa User como anônimo.
                context.User = auth.Principal!;
            }

            await next();
        });
    }

    private static string GetLoginHtml(string? error)
    {
        var assembly = typeof(HangfireAuthEndpoints).Assembly;
        var resources = assembly.GetManifestResourceNames();
        foreach (var r in resources)
            Console.WriteLine(r);
        using var stream = assembly.GetManifestResourceStream(
            "Branef.BRPlantao.API.Configurations.Resources.hangfire-login.html")!;
        using var reader = new StreamReader(stream);
        var html = reader.ReadToEnd();
        var errorAlert = error == "auth_failed"
            ? "<div class='alert alert-danger py-2 mb-3' style='font-size: 0.85rem;'>Usuário ou senha inválidos</div>"
            : string.Empty;
        return html.Replace("{{ERROR}}", errorAlert);
    }
}
