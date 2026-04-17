using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.Users.CommandHandlers;
using Branef.BRPlantao.Application.Users.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Users;

/// <summary>
/// Gerenciamento de usuários do sistema
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/users")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class UsersController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Obtém os dados do usuário autenticado
    /// </summary>
    /// <returns>Dados do usuário atual</returns>
    [HttpGet("current")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(GetCurrentUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetCurrentUserResponse> GetCurrentUser()
    {
        var query = new GetCurrentUserQuery(KeycloakJwtHelper.GetCurrentUserId(), KeycloakJwtHelper.GetCurrentApplicationType());
        return await _requestBus.RequestAsync<GetCurrentUserQuery, GetCurrentUserResponse>(query);
    }

    /// <summary>
    /// Cria um novo usuário backoffice
    /// </summary>
    /// <param name="command">Dados do usuário</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateBackOfficeUser([FromBody] CreateBackOfficeUserCommand command)
    {
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Lista todos os usuários
    /// </summary>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista paginada de usuários</returns>
    [HttpGet]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(GetUsersResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetUsersResult> GetAsync([FromQuery] GetUsersQuery query)
        => await _requestBus.RequestAsync<GetUsersQuery, GetUsersResult>(query);

    /// <summary>
    /// Obtém um usuário pelo ID ou AutenticatorID
    /// </summary>
    /// <param name="id">ID/AutenticatorID do usuário</param>
    /// <returns>Dados do usuário</returns>
    [HttpGet("{id}")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(UserQueryByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserQueryByIdResult>> GetByIdOrAutenticatorIdAsync(
        [FromRoute] string id)
    {
        var result = await _requestBus.RequestAsync<UserQueryById, UserQueryByIdResult>(
            new UserQueryById(id));

        return Ok(result);
    }

    /// <summary>
    /// Atualiza os dados de um usuário
    /// </summary>
    /// <param name="id">ID do usuário</param>
    /// <param name="command">Dados atualizados</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{id}")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update([FromRoute] string id, [FromBody] UpdateUserCommand command)
    {
        command.Id = id;
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Obtém os dados de "Minha Conta" usuário backoffice autenticado
    /// </summary>
    /// <returns>Dados do usuário atual</returns>
    [HttpGet("my-account")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(GetMyAccountBackofficeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetMyAccountBackofficeResponse> GetMyAccount()
    {
        var query = new GetMyAccountBackofficeQuery(KeycloakJwtHelper.GetCurrentUserId());
        return await _requestBus.RequestAsync<GetMyAccountBackofficeQuery, GetMyAccountBackofficeResponse>(query);
    }

    /// <summary>
    /// Atualiza parcialmente os dados de um usuário backoffice autenticado
    /// </summary>
    /// <param name="request">Dados atualizados</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("my-account")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update([FromBody] UpdateMyAccountBackofficeRequest request)
    {
        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = KeycloakJwtHelper.GetCurrentUserId(),
            Name = request.Name,
            Phone = request.Phone,
        };

        await _commandBus.SendAsync(command);
        return NoContent();
    }

    /// <summary>
    /// Altera a senha do usuário autenticado
    /// </summary>
    /// <param name="request">Senha atual e nova senha</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("my-account/change-password")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeMyPassword([FromBody] ChangeMyPasswordRequest request)
    {
        var command = new ChangeMyPasswordCommand
        {
            Id = KeycloakJwtHelper.GetCurrentUserId(),
            CurrentPassword = request.CurrentPassword,
            NewPassword = request.NewPassword
        };
        await _commandBus.SendAsync(command);
        return NoContent();
    }

    /// <summary>
    /// Ativa um usuário
    /// </summary>
    /// <param name="id">ID do usuário</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{id}/activate")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Activate([FromRoute] string id)
    {
        var command = new ActivateUserCommand { Id = id };
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Desativa um usuário
    /// </summary>
    /// <param name="id">ID do usuário</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{id}/deactivate")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Deactivate([FromRoute] string id)
    {
        var command = new DeactivateUserCommand { Id = id };
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove um usuário
    /// </summary>
    /// <param name="id">ID do usuário</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete([FromRoute] string id)
    {
        var command = new DeleteUserCommand { Id = id };
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Atualiza a foto de perfil do usuário
    /// </summary>
    /// <param name="request">Arquivo da foto</param>
    /// <returns>URL da nova foto de perfil</returns>
    [HttpPatch("my-account/profile-picture")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(UpdateUserProfilePictureResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UpdateUserProfilePictureResponse>> UpdateProfilePicture([FromForm] UpdateUserProfilePictureRequest request)
    {
        var command = new UpdateUserProfilePictureCommand() { UserAutenticatorId = KeycloakJwtHelper.GetCurrentUserId(), ProfilePicture = request.ProfilePicture };
        await _commandBus.SendAsync(command);
        return Ok(new UpdateUserProfilePictureResponse(command.ProfilePictureUrl));
    }
}