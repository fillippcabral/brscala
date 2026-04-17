using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.Auths.CommandHandlers;
using Branef.BRPlantao.Application.Auths.Commands;
using Branef.BRPlantao.Application.Auths.Extensions;
using Branef.BRPlantao.Application.Auths.Responses;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Conecti.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Auth;

/// <summary>
/// Autenticação e gerenciamento de sessões
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/auth")]
[EnableRateLimiting("AuthPolicy")]
[Produces("application/json")]
public class AuthController(ICommandBus commandBus, IRequestBus requestBus) : ComumController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Realiza o login do usuário
    /// </summary>
    /// <param name="application">Tipo da aplicação</param>
    /// <param name="request">Credenciais de login</param>
    /// <returns>Dados de autenticação do usuário</returns>
    [HttpPost("{application}/login")]
    [ProducesResponseType(typeof(LoginUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginUserResponse>> Login([FromRoute] ApplicationTypeEnum application, [FromBody] LoginUserRequest request)
    {
        var command = new LoginUserCommand { Email = request.Email, Password = request.Password };
        command.SetApplicationType(application);
        await _commandBus.SendAsync(command);

        var response = command.MapResponse();
        return Ok(response);
    }

    /// <summary>
    /// Atualiza o token de acesso usando o refresh token
    /// </summary>
    /// <param name="application">Tipo da aplicação</param>
    /// <param name="request">Dados do refresh token</param>
    /// <returns>Novos tokens de acesso</returns>
    [HttpPost("{application}/refresh-token")]
    [ProducesResponseType(typeof(RefreshTokenUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RefreshTokenUserResponse>> RefreshToken([FromRoute] ApplicationTypeEnum application, [FromBody] RefreshTokenRequest request)
    {
        var command = new RefreshTokenCommand { RefreshToken = request.RefreshToken, UserAutenticatorId = request.GetUserAutenticatorId() };
        command.SetApplicationType(application);
        await _commandBus.SendAsync(command);
        var response = command.MapResponse();
        return Ok(response);
    }

    /// <summary>
    /// Realiza o logout do usuário
    /// </summary>
    /// <param name="request">Dados do refresh token para invalidação</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("logout")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout([FromBody] LogoutUserRequest request)
    {
        var command = new LogoutUserCommand() { RefreshToken = request.RefreshToken, AutenticatorId = KeycloakJwtHelper.GetCurrentUserId() };
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Solicita redefinição de senha (esqueci minha senha)
    /// </summary>
    /// <param name="application">Tipo da aplicação</param>
    /// <param name="request">Email do usuário</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{application}/forgot-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ForgotPassword([FromRoute] ApplicationTypeEnum application, [FromBody] ForgotChangePasswordRequest request)
    {
        var command = new ForgotChangePasswordCommand() { Email = request.Email};
        command.SetApplicationType(application);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Altera a senha do usuário
    /// </summary>
    /// <param name="application">Tipo da aplicação</param>
    /// <param name="request">Dados para alteração de senha</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{application}/change-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromRoute] ApplicationTypeEnum application, [FromBody] ChangePasswordRequest request)
    {
        var command = new ChangePasswordCommand(request.Token, request.OldPassword, request.NewPassword, request.ConfimedNewPassword);
        command.SetApplicationType(application);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Redefine a senha do usuário
    /// </summary>
    /// <param name="application">Tipo da aplicação</param>
    /// <param name="request">Dados para redefinição de senha</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{application}/reset-password")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetPassword([FromRoute] ApplicationTypeEnum application, [FromBody] ResetPasswordRequest request)
    {
        var command = new ResetPasswordCommand(request.Email, request.NewPassword, request.ConfimedNewPassword);
        command.SetApplicationType(application);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Verifica o email do usuário
    /// </summary>
    /// <param name="application">Tipo da aplicação</param>
    /// <param name="request">Token de verificação</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{application}/verify-email")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VerifyEmail([FromRoute] ApplicationTypeEnum application, [FromBody] VerifyEmailRequest request)
    {
        var command = new VerifyEmailCommand() { Token = request.Token };
        command.SetApplicationType(application);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Reenvia o email de verificação
    /// </summary>
    /// <param name="application">Tipo da aplicação</param>
    /// <param name="request">Email do usuário</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{application}/resend-verify-email")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResendVerifyEmail([FromRoute] ApplicationTypeEnum application, [FromBody] ResendVerifyEmailRequest request)
    {
        var command = new ResendVerifyEmailCommand() { Email = request.Email };
        command.SetApplicationType(application);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Define o tipo de aplicação do usuário
    /// </summary>
    /// <param name="application">Tipo da aplicação</param>
    /// <param name="request">Email do usuário</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{application}/set-user-application-type")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetUserApplicationType([FromRoute] ApplicationTypeEnum application, [FromBody] SetUserApplicationTypeRequest request)
    {
        var command = new SetUserApplicationTypeCommand { Email = request.Email, ApplicationType = application };
        await _commandBus.SendAsync(command);
        return Ok();
    }
}
