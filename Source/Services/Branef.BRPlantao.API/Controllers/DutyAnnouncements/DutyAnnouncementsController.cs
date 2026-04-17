using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Application.DutyAnnouncements.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.DutyAnnouncements;

/// <summary>
/// Gerenciamento de anúncios de plantões
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/duty-announcements")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class DutyAnnouncementsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Cria um novo anúncio de plantão
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="command">Dados do anúncio</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("{institutionId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateAsync([FromRoute] Guid institutionId, [FromBody] CreateDutyAnnouncementCommand command)
    {
        command.SetInstitutionId(institutionId);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Cria um novo anúncio de troca de plantão
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="command">Dados do anúncio</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("{institutionId}/exchange")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateExchangeAsync([FromRoute] Guid institutionId, [FromBody] CreateDutyAnnouncementExchangeCommand command)
    {
        command.SetInstitutionId(institutionId);
        command.SetUserAutenticatorId(KeycloakJwtHelper.GetCurrentUserId());
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove um anúncio de plantão
    /// </summary>
    /// <param name="id">ID do anúncio</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveAsync([FromRoute] Guid id)
    {
        var command = new RemoveDutyAnnouncementCommand(id);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Pausa um anúncio de plantão
    /// </summary>
    /// <param name="id">ID do anúncio</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{id}/pause")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> PauseAsync([FromRoute] Guid id)
    {
        var command = new PauseDutyAnnouncementCommand { Id = id };
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Retoma um anúncio de plantão pausado
    /// </summary>
    /// <param name="id">ID do anúncio</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("{id}/resume")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ResumeAsync([FromRoute] Guid id)
    {
        var command = new ResumeDutyAnnouncementCommand { Id = id };
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Lista os anúncios de plantão de uma instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="request">Filtros de busca</param>
    /// <returns>Lista paginada de anúncios</returns>
    [HttpGet("{institutionId}")]
    [ProducesResponseType(typeof(GetDutyAnnouncementsByInstitutionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetDutyAnnouncementsByInstitutionResult>> GetByInstitutionAsync(
        [FromRoute] Guid institutionId,
        [FromQuery] GetDutyAnnouncementsByInstitutionRequest request)
    {
        var query = new GetDutyAnnouncementsByInstitutionQuery
        {
            InstitutionId = institutionId,
            Page = request.Page,
            PageSize = request.PageSize,
            Month = request.Month,
            Year = request.Year,
            ShiftId = request.ShiftId,
            SpecialtyId = request.SpecialtyId,
            SectorId = request.SectorId,
            Status = request.Status,
            IsExchange = request.IsExchange,
            OrderBy = request.OrderBy,
            OrderByDirection = request.OrderByDirection
        };

        var result = await _requestBus.RequestAsync<GetDutyAnnouncementsByInstitutionQuery, GetDutyAnnouncementsByInstitutionResult>(query);
        return Ok(result);
    }

    /// <summary>
    /// Lista os anúncios de plantão para o usuário médico autenticado
    /// </summary>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Dados do anúncio</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetDutyAnnouncementsResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetDutyAnnouncementsResult>> GetAsync([FromQuery] GetDutyAnnouncementsQuery query)
    {
        query.UserDoctorAutenticatorId = KeycloakJwtHelper.GetCurrentUserId();
        var result = await _requestBus.RequestAsync<GetDutyAnnouncementsQuery, GetDutyAnnouncementsResult>(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtém os detalhes de um anúncio de plantão
    /// </summary>
    /// <param name="id">ID do anúncio</param>
    /// <returns>Dados do anúncio</returns>
    [HttpGet("{id}/details")]
    [ProducesResponseType(typeof(GetDutyAnnouncementByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetDutyAnnouncementByIdResult>> GetByIdAsync([FromRoute] Guid id)
    {
        var query = new GetDutyAnnouncementByIdQuery { Id = id };
        var result = await _requestBus.RequestAsync<GetDutyAnnouncementByIdQuery, GetDutyAnnouncementByIdResult>(query);
        return Ok(result);
    }


    /// <summary>
    /// Retorna a quantidade de anúncios de plantão em cada status para uma instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="request">Filtros de busca</param>
    /// <returns>Contagem de anúncios por status</returns>
    [HttpGet("{institutionId}/status-count")]
    [ProducesResponseType(typeof(GetDutyAnnouncementsStatusCountByInstitutionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetDutyAnnouncementsStatusCountByInstitutionResult>> GetStatusCountByInstitutionAsync(
        [FromRoute] Guid institutionId,
        [FromQuery] GetDutyAnnouncementsStatusCountByInstitutionRequest request)
    {
        var query = new GetDutyAnnouncementsStatusCountByInstitutionQuery
        {
            InstitutionId = institutionId,
            IsExchange = request.IsExchange
        };

        var result = await _requestBus.RequestAsync<GetDutyAnnouncementsStatusCountByInstitutionQuery, GetDutyAnnouncementsStatusCountByInstitutionResult>(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtém os anúncios de plantão anunciados pelo usuário médico autenticado
    /// </summary>
    /// <returns>Dados do anúncio</returns>
    [HttpGet("user-doctor-announcements")]
    [ProducesResponseType(typeof(GetDutyAnnouncementsByUserAutenticatorIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetDutyAnnouncementsByUserAutenticatorIdResult>> GetByUserAutenticatorIdAsync(
        [FromQuery] GetDutyAnnouncementsByUserAutenticatorIdQuery query)
    {
        query.UserDoctorAutenticatorId = KeycloakJwtHelper.GetCurrentUserId();
        var result = await _requestBus.RequestAsync
            <GetDutyAnnouncementsByUserAutenticatorIdQuery, GetDutyAnnouncementsByUserAutenticatorIdResult>(query);

        return Ok(result);
    }
}
