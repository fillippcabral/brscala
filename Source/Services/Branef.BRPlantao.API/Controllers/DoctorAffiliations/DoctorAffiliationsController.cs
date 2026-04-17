using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers;
using Branef.BRPlantao.Application.DoctorAffiliations.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.DoctorAffiliations;

/// <summary>
/// Gerenciamento de afiliações de médicos a instituições
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/doctor-affiliations")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class DoctorAffiliationsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Envia convite de afiliação para um médico
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="request">Email do médico</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("{institutionId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> InviteAsync([FromRoute] Guid institutionId, [FromBody] SendAffiliationInviteRequest request)
    {
        var command = new SendAffiliationInviteCommand {InstitutionId = institutionId, Email = request.Email };
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Lista as afiliações de médicos de uma instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista de afiliações</returns>
    [HttpGet("{institutionId}")]
    [ProducesResponseType(typeof(GetInstitutionDoctorAffiliationsResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetInstitutionDoctorAffiliationsResult>> GetByInstitutionIdAsync([FromRoute] Guid institutionId, [FromQuery] GetInstitutionDoctorAffiliationsQuery query)
    {
        query.InstitutionId = institutionId;
        return await _requestBus.RequestAsync<GetInstitutionDoctorAffiliationsQuery, GetInstitutionDoctorAffiliationsResult>(query);
    }

    /// <summary>
    /// Obtém uma afiliação específica por id
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID da afiliação</param>
    /// <returns>Dados da afiliação</returns>
    [HttpGet("{id}/institutions/{institutionId}")]
    [ProducesResponseType(typeof(GetDoctorAffiliationByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetDoctorAffiliationByIdResult>> GetByIdAsync([FromRoute] Guid institutionId, [FromRoute] Guid id)
    {
        var query = new GetDoctorAffiliationByIdQuery(id, institutionId);
        return await _requestBus.RequestAsync<GetDoctorAffiliationByIdQuery, GetDoctorAffiliationByIdResult>(query);
    }

    /// <summary>
    /// Obtém médico afiliado por id
    /// </summary>
    /// <param name="userDoctorId">ID do usuario médico</param>
    /// <param name="id">ID da afiliação</param>
    /// <returns>Dados da afiliação</returns>
    [HttpGet("{id}/doctors/{userDoctorId}")]
    [ProducesResponseType(typeof(GetDoctorAffiliationByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetUserDoctorByAffiliationIdResult>> GetDoctorByIdAsync([FromRoute] Guid id, [FromRoute] string userDoctorId)
    {
        var query = new GetUserDoctorByAffiliationIdQuery(userDoctorId, id);
        return await _requestBus.RequestAsync<GetUserDoctorByAffiliationIdQuery, GetUserDoctorByAffiliationIdResult>(query);
    }

    /// <summary>
    /// Atualiza o status de ativação de uma afiliação
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID da afiliação</param>
    /// <param name="command">Novo status</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{institutionId}/active-status/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateActiveStatusAsync([FromRoute] Guid institutionId, Guid id, [FromBody] UpdateDoctorAffiliationActiveStatusCommand command)
    {
        command.SetIds(institutionId, id);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Desativa a afiliação do médico através de sua própria ação.
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("institutions/{institutionId}/self-deactivate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SelfDeactivateAsync([FromRoute] Guid institutionId)
    {
        await _commandBus.SendAsync(new SelfDeactivateDoctorAffiliationCommand(institutionId, KeycloakJwtHelper.GetCurrentUserId()));

        return Ok();
    }

    /// <summary>
    /// Remove uma afiliação de médico
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID da afiliação</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveAsync([FromRoute] Guid institutionId, Guid id)
    {
        await _commandBus.SendAsync(new RemoveDoctorAffiliationCommand(institutionId, id));
        return Ok();
    }

    /// <summary>
    /// Lista os convites de afiliação de um usuário
    /// </summary>
    /// <param name="userId">ID do usuário</param>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista de convites</returns>
    [HttpGet("{userId}/user-invites")]
    [ProducesResponseType(typeof(GetAffiliationsInvitesByUserIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetAffiliationsInvitesByUserIdResult>> GetInvitesByUserIdAsync([FromRoute] string userId, [FromQuery] GetAffiliationsInvitesByUserIdQuery query)
    {
        query.UserId = userId;
        return await _requestBus.RequestAsync<GetAffiliationsInvitesByUserIdQuery, GetAffiliationsInvitesByUserIdResult>(query);
    }

    /// <summary>
    /// Lista os convites de afiliação de uma instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista de convites</returns>
    [HttpGet("{institutionId}/institution-invites")]
    [ProducesResponseType(typeof(GetInstitutionAffiliationInvitesResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetInstitutionAffiliationInvitesResult>> GetInvitesByInstitutionIdAsync([FromRoute] Guid institutionId, [FromQuery] GetInstitutionAffiliationInvitesQuery query)
    {
        query.InstitutionId = institutionId;
        return await _requestBus.RequestAsync<GetInstitutionAffiliationInvitesQuery, GetInstitutionAffiliationInvitesResult>(query);
    }

    /// <summary>
    /// Aceita um convite de afiliação
    /// </summary>
    /// <param name="inviteId">ID do convite</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{inviteId}/accept-invite")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AcceptAsync([FromRoute] Guid inviteId)
    {
        var command = new AcceptAffiliationInviteCommand(inviteId, KeycloakJwtHelper.GetCurrentUserId());
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Rejeita um convite de afiliação
    /// </summary>
    /// <param name="inviteId">ID do convite</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{inviteId}/reject-invite")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RejectAsync([FromRoute] Guid inviteId)
    {
        var command = new RejectAffiliationInviteCommand(inviteId, KeycloakJwtHelper.GetCurrentUserId());
        await _commandBus.SendAsync(command);
        return Ok();
    }
}