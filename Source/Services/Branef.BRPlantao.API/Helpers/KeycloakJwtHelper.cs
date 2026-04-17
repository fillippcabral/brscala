using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using System.IdentityModel.Tokens.Jwt;

namespace Branef.BRPlantao.API.Helpers;

public record CurrentUser(string? AutenteticatorId, string? Email, string? Name, string? UserApplicationType);

/// <summary>
/// Helper estático para extração de claims e token JWT provenientes do Keycloak via <see cref="IHttpContextAccessor"/>.
/// </summary>
public static class KeycloakJwtHelper
{
    private static IHttpContextAccessor? _httpContextAccessor;

    /// <summary>
    /// Configura o <see cref="IHttpContextAccessor"/> utilizado para acessar o contexto HTTP.
    /// Deve ser chamado na inicialização da aplicação (ex: <c>Program.cs</c>).
    /// </summary>
    /// <param name="httpContextAccessor">Instância do <see cref="IHttpContextAccessor"/>.</param>
    public static void Configure(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Extrai o token JWT bruto do header <c>Authorization</c> da requisição atual.
    /// </summary>
    /// <returns>O token JWT sem o prefixo "Bearer ", ou <c>null</c> caso o header esteja ausente ou inválido.</returns>
    public static string? GetRawToken()
    {
        var authorizationHeader = _httpContextAccessor?.HttpContext?.Request.Headers["Authorization"].ToString();

        if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
            return null;

        return authorizationHeader["Bearer ".Length..];
    }

    /// <summary>
    /// Retorna o valor de um claim específico do token JWT da requisição atual.
    /// </summary>
    /// <param name="claimType">O tipo do claim a ser extraído (ex: "sub", "email").</param>
    /// <returns>O valor do claim, ou <c>null</c> caso o token seja inválido ou o claim não exista.</returns>
    private static string? GetTokenClaim(string claimType)
    {
        var token = GetRawToken();

        if (string.IsNullOrEmpty(token))
            return null;

        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(token);

        return jwtToken.Claims.FirstOrDefault(c => c.Type == claimType)?.Value;
    }

    /// <summary>
    /// Retorna o identificador único do usuário autenticado (<c>sub</c> claim).
    /// </summary>
    /// <returns>O valor do claim <c>sub</c>, ou <c>null</c> caso não esteja presente.</returns>
    public static string? GetCurrentUserId()
        => GetTokenClaim("sub");

    /// <summary>
    /// Retorna o tipo de aplicação do usuário autenticado com base no claim <c>user_application_type</c>.
    /// </summary>
    /// <returns>O <see cref="ApplicationTypeEnum"/> correspondente ao tipo de aplicação.</returns>
    /// <exception cref="InternalErrorException">
    /// Lançada quando o claim <c>user_application_type</c> está ausente ou contém um valor desconhecido.
    /// </exception>
    public static ApplicationTypeEnum GetCurrentApplicationType()
    {
        var userApplicationType = GetTokenClaim("user_application_type");

        if (string.IsNullOrEmpty(userApplicationType))
            throw new InternalErrorException("GetCurrentApplicationType", "User application type claim is missing");

        return userApplicationType.ToLower() switch
        {
            "backoffice" => ApplicationTypeEnum.BackOffice,
            "institution" => ApplicationTypeEnum.Institution,
            "doctor" => ApplicationTypeEnum.Doctor,
            _ => throw new InternalErrorException("GetCurrentApplicationType", $"Unknown application type: {userApplicationType}")
        };
    }
}