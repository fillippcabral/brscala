using Branef.BRPlantao.Application.MedicalSpecialties.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.MedicalSpecialties;

/// <summary>
/// Gerenciamento de especialidades médicas
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/medical-specialties")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class MedicalSpecialtiesController(IRequestBus requestBus) : BaseController
{
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Lista as especialidades médicas
    /// </summary>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista de especialidades médicas</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetMedicalSpecialtiesResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetMedicalSpecialtiesResult>> GetAsync([FromQuery] GetMedicalSpecialtiesQuery query)
    {
        var result = await _requestBus.RequestAsync<GetMedicalSpecialtiesQuery, GetMedicalSpecialtiesResult>(query);
        return Ok(result);
    }
}
