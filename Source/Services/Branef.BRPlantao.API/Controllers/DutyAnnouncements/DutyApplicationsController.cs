using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Application.DutyAnnouncements.QueryHandlers;
using Branef.BRPlantao.Application.DutyApplications.CommandHandlers;
using Branef.BRPlantao.Application.DutyApplications.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.DutyAnnouncements;

/// <summary>
/// Gerenciamento de candidaturas a plantões
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/duty-announcements/{dutyAnnoucementId}/applications")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class DutyApplicationsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Cria uma candidatura a um anúncio de plantão
    /// </summary>
    /// <param name="dutyAnnoucementId">ID do anúncio</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateAsync([FromRoute] Guid dutyAnnoucementId)
    {
        var command = new CreateDutyApplicationCommand(dutyAnnoucementId, KeycloakJwtHelper.GetCurrentUserId());
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Lista as candidaturas de um anúncio de plantão
    /// </summary>
    /// <param name="dutyAnnoucementId">ID do anúncio</param>
    /// <returns>Lista de candidaturas</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetDutyApplicationsByAnnouncementIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetDutyApplicationsByAnnouncementIdResult>> GetApplicationsAsync([FromRoute] Guid dutyAnnoucementId)
    {
        var query = new GetDutyApplicationsByAnnouncementIdQuery { DutyAnnouncementId = dutyAnnoucementId };
        var result = await _requestBus.RequestAsync<GetDutyApplicationsByAnnouncementIdQuery, GetDutyApplicationsByAnnouncementIdResult>(query);
        return Ok(result);
    }

    /// <summary>
    /// Lista as candidaturas de anúncios de plantões de um médico autenticado
    /// </summary>
    /// <returns>Lista de candidaturas de um médico autenticado</returns>
    [HttpGet("~/v{version:apiVersion}/duty-announcements/applications/user-doctor/pending")]
    [ProducesResponseType(typeof(GetPendingDutyApplicationsByDoctorResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GetPendingDutyApplicationsByDoctorResult>> GetByDoctorAsync(
        [FromQuery] GetPendingDutyApplicationsByDoctorQuery query)
    {
        var result = await _requestBus.RequestAsync<GetPendingDutyApplicationsByDoctorQuery, GetPendingDutyApplicationsByDoctorResult>
            (query with { UserDoctorAutenticatorId = KeycloakJwtHelper.GetCurrentUserId() });

        return Ok(result);
    }

    /// <summary>
    /// Rejeita um médico interessado no plantão
    /// </summary>
    /// <param name="dutyAnnoucementId">ID do anúncio</param>
    /// <param name="id">ID da candidatura</param>
    /// <param name="request">Justificativa da rejeição</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{id}/reject-interested-doctor")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RejectInterestedDoctorAsync([FromRoute] Guid dutyAnnoucementId, [FromRoute] Guid id,
        [FromBody] RejectInterestedDoctorRequest request)
    {
        var command = new RejectInterestedDoctorCommand
        {
            Id = dutyAnnoucementId,
            DutyApplicationId = id,
            Justification = request.Justification
        };

        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Aceita um médico interessado no plantão
    /// </summary>
    /// <param name="dutyAnnoucementId">ID do anúncio</param>
    /// <param name="id">ID da candidatura</param>
    /// <param name="request">Opções de aceitação</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{id}/accept-interested-doctor")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AcceptInterestedDoctorAsync([FromRoute] Guid dutyAnnoucementId, [FromRoute] Guid id, [FromBody] AcceptInterestedDoctorRequest request)
    {
        var command = new AcceptInterestedDoctorCommand
        {
            Id = dutyAnnoucementId,
            DutyApplicationId = id,
            ShouldAffiliateDoctor = request.ShouldAffiliateDoctor
        };

        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove uma candidatura a plantão
    /// </summary>
    /// <param name="dutyAnnoucementId">ID do anúncio</param>
    /// <param name="id">ID da candidatura</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveAsync([FromRoute] Guid dutyAnnoucementId, [FromRoute] Guid id)
    {
        var command = new RemoveDutyApplicationCommand(id, dutyAnnoucementId, KeycloakJwtHelper.GetCurrentUserId());
        await _commandBus.SendAsync(command);
        return Ok();
    }
}
