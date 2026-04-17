using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Reports;

/// <summary>
/// Consulta de exportações de relatórios do usuário autenticado
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/user/export-requests")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class UserExportRequestsController(IRequestBus requestBus) : BaseController
{
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Retorna a lista paginada de exportações de relatórios solicitadas pelo usuário autenticado
    /// </summary>
    /// <param name="query">Filtros e paginação</param>
    /// <returns>Lista paginada de exportações</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetUserExportRequestsResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetUserExportRequestsResult>> GetAsync(
        [FromQuery] GetUserExportRequestsQuery query)
    {
        query.RequestUserAuthenticatorId = KeycloakJwtHelper.GetCurrentUserId();

        var result = await _requestBus.RequestAsync<GetUserExportRequestsQuery, GetUserExportRequestsResult>(query);

        return Ok(result);
    }
}
