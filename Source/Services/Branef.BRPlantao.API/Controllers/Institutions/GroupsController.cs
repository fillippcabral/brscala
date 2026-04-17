using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.Groups.CommandHandlers;
using Branef.BRPlantao.Application.Groups.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Institutions;

/// <summary>
/// Gerenciamento de grupos de uma instituição
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/institutions/{institutionId}/groups")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class GroupsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Cria um novo grupo na instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="command">Dados do grupo</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromRoute] Guid institutionId, [FromBody] CreateGroupCommand command)
    {
        command.SetInstitutionId(institutionId);

        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Atualiza um grupo
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID do grupo</param>
    /// <param name="command">Dados atualizados</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateGroup([FromRoute] Guid institutionId, [FromRoute] Guid id, [FromBody] UpdateGroupCommand command)
    {
        command.SetInstitutionId(institutionId);
        command.SetGroupId(id);

        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove um grupo
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID do grupo</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Remove([FromRoute] Guid institutionId, [FromRoute] Guid id)
    {
        var command = new RemoveGroupCommand(id, institutionId);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove um membro de um grupo
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID do grupo</param>
    /// <param name="memberId">ID do membro</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}/{memberId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveMember([FromRoute] Guid institutionId, [FromRoute] Guid id, [FromRoute] Guid memberId)
    {
        var command = new RemoveGroupMemberCommand(id, memberId, institutionId);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove como membro do grupo especificado, o médico que realizou a ação.
    /// </summary>
    /// <param name="institutionId">O ID da instituição do grupo.</param>
    /// <param name="id">O ID do grupo.</param>
    /// <returns>Resultado da operação.</returns>
    [HttpDelete("{id}/self-remove-member")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SelfRemoveMemberAsync([FromRoute] Guid institutionId, Guid id)
    {
        await _commandBus.SendAsync(new SelfRemoveGroupMemberCommand(KeycloakJwtHelper.GetCurrentUserId(), id, institutionId));

        return Ok();
    }

    /// <summary>
    /// Lista os grupos de uma instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="request">Filtros de busca</param>
    /// <returns>Lista de grupos</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetGroupsByInstitutionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetGroupsByInstitutionResult> Get([FromRoute] Guid institutionId, [FromQuery] GetGroupsByInstitutionRequest request)
    {
        var query = new GetGroupsByInstitutionQuery
        {
            InstitutionId = institutionId,
            Page = request.Page,
            PageSize = request.PageSize,
            OrderBy = request.OrderBy,
            OrderByDirection = request.OrderByDirection
        };

        return await _requestBus.RequestAsync<GetGroupsByInstitutionQuery, GetGroupsByInstitutionResult>(query);
    }

    /// <summary>
    /// Lista os grupos de uma instituição do médico autenticado
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <returns>Lista de grupos da instituição</returns>
    [HttpGet("doctor-groups")]
    [ProducesResponseType(typeof(GetGroupsByDoctorResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetGroupsByDoctorResult>> GetByDoctorAsync(
        [FromRoute] Guid institutionId)
    {
        var result = await _requestBus.RequestAsync<GetGroupsByDoctorQuery, GetGroupsByDoctorResult>(
            new GetGroupsByDoctorQuery(KeycloakJwtHelper.GetCurrentUserId(), institutionId));

        return Ok(result);
    }

    /// <summary>
    /// Lista resumos de todos os grupos do médico autenticado
    /// </summary>
    /// <returns>Lista de resumos de todos os grupos de um médico autenticado</returns>
    [HttpGet("~/v{version:apiVersion}/institutions/groups/doctor-group-summaries")]
    [ProducesResponseType(typeof(GetGroupSummariesByDoctorResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetGroupSummariesByDoctorResult>> GetSummariesByDoctorAsync()
    {
        var result = await _requestBus.RequestAsync<GetGroupSummariesByDoctorQuery, GetGroupSummariesByDoctorResult>(
            new GetGroupSummariesByDoctorQuery(KeycloakJwtHelper.GetCurrentUserId()));

        return Ok(result);
    }

    /// <summary>
    /// Obtém um grupo por ID
    /// </summary>
    /// <param name="id">ID do grupo</param>
    /// <returns>Dados do grupo</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetGroupByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetGroupByIdResult> GetById([FromRoute] string id)
    {
        var query = new GetGroupByIdQuery(id);
        return await _requestBus.RequestAsync<GetGroupByIdQuery, GetGroupByIdResult>(query);
    }
}