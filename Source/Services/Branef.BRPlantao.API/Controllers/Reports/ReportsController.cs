using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.Reports.CommandHandlers;
using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Reports;

/// <summary>
/// Relatórios gerenciais da instituição
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/institutions/{institutionId}/reports")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class ReportsController(IRequestBus requestBus, ICommandBus commandBus) : BaseController
{
    private readonly IRequestBus _requestBus = requestBus;
    private readonly ICommandBus _commandBus = commandBus;

    /// <summary>
    /// Retorna o histórico paginado de plantões realizados na instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="query">Filtros e paginação</param>
    /// <returns>Lista paginada de plantões realizados</returns>
    [HttpGet("duty-history")]
    [ProducesResponseType(typeof(GetDutyHistoryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetDutyHistoryResult>> GetDutyHistoryAsync(
        [FromRoute] Guid institutionId,
        [FromQuery] GetDutyHistoryQuery query)
    {
        query.InstitutionId = institutionId;

        var result = await _requestBus.RequestAsync<GetDutyHistoryQuery, GetDutyHistoryResult>(query);

        return Ok(result);
    }

    /// <summary>
    /// Retorna o histórico paginado de anúncios de plantão da instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="query">Filtros e paginação</param>
    /// <returns>Lista paginada de anúncios de plantão</returns>
    [HttpGet("announcement-history")]
    [ProducesResponseType(typeof(GetDutyAnnouncementHistoryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetDutyAnnouncementHistoryResult>> GetDutyAnnouncementHistoryAsync(
        [FromRoute] Guid institutionId,
        [FromQuery] GetDutyAnnouncementHistoryQuery query)
    {
        query.InstitutionId = institutionId;

        var result = await _requestBus.RequestAsync<GetDutyAnnouncementHistoryQuery, GetDutyAnnouncementHistoryResult>(query);

        return Ok(result);
    }

    /// <summary>
    /// Retorna o histórico paginado de trocas de plantão da instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="query">Filtros e paginação</param>
    /// <returns>Lista paginada de trocas de plantão</returns>
    [HttpGet("exchange-history")]
    [ProducesResponseType(typeof(GetDutyExchangeHistoryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetDutyExchangeHistoryResult>> GetDutyExchangeHistoryAsync(
        [FromRoute] Guid institutionId,
        [FromQuery] GetDutyExchangeHistoryQuery query)
    {
        query.InstitutionId = institutionId;

        var result = await _requestBus.RequestAsync<GetDutyExchangeHistoryQuery, GetDutyExchangeHistoryResult>(query);

        return Ok(result);
    }

    /// <summary>
    /// Solicita exportação do histórico de plantões da instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="request">Filtros</param>
    [HttpPost("duty-history/export")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ExportDutyHistoryAsync(
        [FromRoute] Guid institutionId,
        [FromBody] ExportDutyHistoryRequest request)
    {
        var command = new ExportDutyHistoryCommand
        {
            InstitutionId = institutionId,
            RequestUserAuthenticatorId = KeycloakJwtHelper.GetCurrentUserId(),
            Month = request.Month,
            Year = request.Year,
            Search = request.Search,
            UserDoctorId = request.UserDoctorId,
            ShiftId = request.ShiftId,
            SpecialtyId = request.SpecialtyId,
            SectorId = request.SectorId,
        };

        await _commandBus.SendAsync(command);
        return Accepted(new { id = command.Id });
    }

    /// <summary>
    /// Solicita exportação do histórico de anúncios de plantão da instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="request">Filtros</param>
    [HttpPost("announcement-history/export")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ExportDutyAnnouncementHistoryAsync(
        [FromRoute] Guid institutionId,
        [FromBody] ExportDutyAnnouncementHistoryRequest request)
    {
        var command = new ExportDutyAnnouncementHistoryCommand
        {
            InstitutionId = institutionId,
            RequestUserAuthenticatorId = KeycloakJwtHelper.GetCurrentUserId(),
            Month = request.Month,
            Year = request.Year,
            Search = request.Search,
            UserDoctorId = request.UserDoctorId,
            ShiftId = request.ShiftId,
            SectorId = request.SectorId,
        };

        await _commandBus.SendAsync(command);
        return Accepted(new { id = command.Id });
    }

    /// <summary>
    /// Solicita exportação do histórico de trocas de plantão da instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="request">Filtros</param>
    [HttpPost("exchange-history/export")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ExportDutyExchangeHistoryAsync(
        [FromRoute] Guid institutionId,
        [FromBody] ExportDutyExchangeHistoryRequest request)
    {
        var command = new ExportDutyExchangeHistoryCommand
        {
            InstitutionId = institutionId,
            RequestUserAuthenticatorId = KeycloakJwtHelper.GetCurrentUserId(),
            Month = request.Month,
            Year = request.Year,
            Search = request.Search,
            UserDoctorId = request.UserDoctorId,
            ShiftId = request.ShiftId,
            SectorId = request.SectorId,
        };

        await _commandBus.SendAsync(command);
        return Accepted(new { id = command.Id });
    }
}
