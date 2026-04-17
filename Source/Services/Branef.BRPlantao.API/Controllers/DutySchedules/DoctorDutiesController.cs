using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.DoctorDuties.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.DutySchedules;

/// <summary>
/// Gerenciamento de plantões associados a um médico
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/doctor-duties")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class DoctorDutiesController(IRequestBus requestBus) : BaseController
{
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Obtém todos os próximos plantões para uma instituição específica
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="query">Filtros da query</param>
    /// <returns>Listagem dos plantões do plantonista por instituição.</returns>
    [HttpGet("upcoming/{institutionId}")]
    [ProducesResponseType(typeof(GetUpcomingDoctorDutiesByInstitutionIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetUpcomingDoctorDutiesByInstitutionIdResult>> GetUpcomingByInstitutionIdAsync(
        [FromRoute] Guid institutionId, [FromQuery] GetUpcomingDoctorDutiesByInstitutionIdQuery query)
    {
        var result = await _requestBus.RequestAsync<GetUpcomingDoctorDutiesByInstitutionIdQuery, GetUpcomingDoctorDutiesByInstitutionIdResult>
            (query with { InstitutionId = institutionId, AutenticatorId = KeycloakJwtHelper.GetCurrentUserId() });

        return Ok(result);
    }

    /// <summary>
    /// Obtém todos os próximos plantões associados a um médico
    /// </summary>
    /// <param name="query">Filtros da query</param>
    /// <returns>Listagem dos plantões do plantonista.</returns>
    [HttpGet("upcoming")]
    [ProducesResponseType(typeof(GetUpcomingDutiesByAutenticatorIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetUpcomingDutiesByAutenticatorIdResult>> GetUpcomingByAutenticatorIdAsync(
        [FromQuery] GetUpcomingDutiesByAutenticatorIdQuery query)
    {
        var result = await _requestBus.RequestAsync<GetUpcomingDutiesByAutenticatorIdQuery, GetUpcomingDutiesByAutenticatorIdResult>
            (query with { AutenticatorId = KeycloakJwtHelper.GetCurrentUserId() });

        return Ok(result);
    }

    /// <summary>
    /// Obtém as datas dos plantões do médico por mês
    /// </summary>
    /// <param name="query">Filtros da query</param>
    /// <returns>Listagem das datas dos plantões do plantonista.</returns>
    [HttpGet("monthly-dates")]
    [ProducesResponseType(typeof(GetMonthlyDutyDatesByAutenticatorIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetMonthlyDutyDatesByAutenticatorIdResult>> GetMonthlyDatesByAutenticatorIdAsync(
        [FromQuery] GetMonthlyDutyDatesByAutenticatorIdQuery query)
    {
        var result = await _requestBus.RequestAsync<GetMonthlyDutyDatesByAutenticatorIdQuery, GetMonthlyDutyDatesByAutenticatorIdResult>
            (query with { AutenticatorId = KeycloakJwtHelper.GetCurrentUserId() });

        return Ok(result);
    }
}
