using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.UserInstitutions.CommandHandlers;
using Branef.BRPlantao.Application.UserInstitutions.QueryHandler;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Users;

/// <summary>
/// Gerenciamento de usuários vinculados a instituições
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/users-institutions/{institutionId}")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class UserInstitutionsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Cria um novo usuário vinculado a uma instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="command">Dados do usuário</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateAsync([FromRoute] Guid institutionId, [FromBody] CreateUserInstitutionCommand command)
    {
        command.InstitutionId = institutionId;
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Obtém os dados do usuário de instituição autenticado
    /// </summary>
    /// <returns>Dados do usuário atual</returns>
    [HttpGet("~/v{version:apiVersion}/users-institutions/current-user")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(GetCurrentUserInstitutionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetCurrentUserInstitutionResponse> GetCurrentUserAsync()
    {
        var query = new GetCurrentUserInstitutionQuery(KeycloakJwtHelper.GetCurrentUserId());
        return await _requestBus.RequestAsync<GetCurrentUserInstitutionQuery, GetCurrentUserInstitutionResponse>(query);
    }

    /// <summary>
    /// Obtém os dados de "Minha Conta" do usuário de instituição autenticado
    /// </summary>
    /// <returns>Perfil do usuário atual</returns>
    [HttpGet("my-account")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(GetMyAccountInstitutionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetMyAccountInstitutionResponse> GetMyAccount()
    {
        var query = new GetMyAccountInstitutionQuery(KeycloakJwtHelper.GetCurrentUserId());
        return await _requestBus.RequestAsync<GetMyAccountInstitutionQuery, GetMyAccountInstitutionResponse>(query);
    }

    /// <summary>
    /// Atualiza parcialmente os dados do usuário de instituição autenticado
    /// </summary>
    /// <param name="request">Dados atualizados</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("my-account")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateMyAccountAsync([FromBody] UpdateMyAccountInstitutionRequest request)
    {
        var command = new UpdateMyAccountInstitutionCommand
        {
            Id = KeycloakJwtHelper.GetCurrentUserId(),
            Name = request.Name,
            Phone = request.Phone,
        };

        await _commandBus.SendAsync(command);
        return NoContent();
    }

    /// <summary>
    /// Lista os usuários de uma instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista paginada de usuários da instituição</returns>
    [HttpGet]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(GetUserInstitutionsResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetUserInstitutionsResult> GetAsync([FromRoute] Guid institutionId, [FromQuery] GetUserInstitutionsQuery query)
    {
        query.InstitutionId = institutionId;
        return await _requestBus.RequestAsync<GetUserInstitutionsQuery, GetUserInstitutionsResult>(query);
    }

    /// <summary>
    /// Obtém um usuário específico de uma instituição
    /// </summary>
    /// <param name="userId">ID do usuário</param>
    /// <param name="institutionId">ID da instituição</param>
    /// <returns>Dados do usuário na instituição</returns>
    [HttpGet("{userId}")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(GetUserInstitutionByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetUserInstitutionByIdResult> GetByIdAsync([FromRoute] string userId, [FromRoute] Guid institutionId)
    {
        var query = new GetUserInstitutionByIdQuery { Id = userId, InstitutionId = institutionId };
        return await _requestBus.RequestAsync<GetUserInstitutionByIdQuery, GetUserInstitutionByIdResult>(query);
    }

    /// <summary>
    /// Atualiza os dados de um usuário na instituição
    /// </summary>
    /// <param name="userId">ID do usuário</param>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="request">Dados atualizados</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{userId}")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateAsync([FromRoute] string userId, [FromRoute] Guid institutionId, [FromBody] UpdateInstitutionUserRequest request)
    {
        var command = new UpdateInstitutionUserCommand
        {
            Id = userId,
            InstitutionId = institutionId,
            Name = request.Name,
            Phone = request.Phone,
            IsResponsible = request.IsResponsible,
            UnitIds = request.UnitIds,
        };

        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove o vínculo de um usuário com uma unidade da instituição
    /// </summary>
    /// <param name="userId">ID do usuário</param>
    /// <param name="unitId">ID da unidade</param>
    /// <param name="institutionId">ID da instituição gestora</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{userId}/unities/{unitId}")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UnlinkUnitAsync([FromRoute] string userId, [FromRoute] Guid unitId, [FromRoute] Guid institutionId)
    {
        var command = new UnlinkUserInstitutionCommand
        {
            UserInstitutionId = userId,
            UnitId = unitId,
            InstitutionId = institutionId,
        };

        await _commandBus.SendAsync(command);
        return NoContent();
    }
}
