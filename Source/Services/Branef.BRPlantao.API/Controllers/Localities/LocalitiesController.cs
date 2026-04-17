using Branef.BRPlantao.Application.Localities.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Localities;

/// <summary>
/// Consulta de localidades (estados, cidades e endereços)
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/localities")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class LocalitiesController(IRequestBus requestBus) : BaseController
{
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Lista os estados
    /// </summary>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista de estados</returns>
    [HttpGet("states")]
    [ProducesResponseType(typeof(GetStatesQueryResponse), StatusCodes.Status200OK)]
    public async Task<GetStatesQueryResponse> GetStates([FromQuery] GetStatesQuery query)
        => await _requestBus.RequestAsync<GetStatesQuery, GetStatesQueryResponse>(query);

    /// <summary>
    /// Lista as cidades de um estado
    /// </summary>
    /// <param name="stateId">ID do estado</param>
    /// <returns>Lista de cidades</returns>
    [HttpGet("{stateId}/cities")]
    [ProducesResponseType(typeof(GetCitiesQueryResponse), StatusCodes.Status200OK)]
    public async Task<GetCitiesQueryResponse> GetCities([FromRoute] int stateId)
    {
        var query = new GetCitiesQuery(stateId);
        return await _requestBus.RequestAsync<GetCitiesQuery, GetCitiesQueryResponse>(query);
    }

    /// <summary>
    /// Obtém o endereço pelo CEP
    /// </summary>
    /// <param name="zipcode">CEP</param>
    /// <returns>Dados do endereço</returns>
    [HttpGet("{zipcode}/address")]
    [ProducesResponseType(typeof(GetAddressByZipcodeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<GetAddressByZipcodeResponse> GetAddress([FromRoute] string zipcode)
    {
        var query = new GetAddressByZipcodeQuery(zipcode);
        return await _requestBus.RequestAsync<GetAddressByZipcodeQuery, GetAddressByZipcodeResponse>(query);
    }

    /// <summary>
    /// Lista os nomes de instituições de ensino superior ativas
    /// </summary>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista de nomes de instituições</returns>
    [HttpGet("higher-education-institution-names")]
    [ProducesResponseType(typeof(GetActiveHigherEducationInstitutionNamesResult), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetActiveHigherEducationInstitutionNamesResult>> GetActiveHigherEducationInstitutionNamesAsync(
        [FromQuery] GetActiveHigherEducationInstitutionNamesQuery query)
    {
        var result = await _requestBus.RequestAsync
            <GetActiveHigherEducationInstitutionNamesQuery, GetActiveHigherEducationInstitutionNamesResult>(query);

        return Ok(result);
    }
}