using Branef.BRPlantao.Application.Sectors.CommandHandlers;
using Branef.BRPlantao.Application.Sectors.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Institutions;

/// <summary>
/// Gerenciamento de setores de uma instituição
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/institutions/{institutionId}/sectors")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class SectorsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Cria um novo setor na instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="command">Dados do setor</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromRoute] Guid institutionId, [FromBody] CreateSectorCommand command)
    {
        command.SetInstitutionId(institutionId);

        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Atualiza um setor
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID do setor</param>
    /// <param name="command">Dados atualizados</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update([FromRoute] Guid institutionId,[FromRoute] Guid id, [FromBody] UpdateSectorCommand command)
    {
        command.SetInstitutionId(institutionId);
        command.SetSectorId(id);

        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove um setor
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID do setor</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Remove([FromRoute] Guid institutionId, [FromRoute] Guid id)
    {
        var command = new RemoveSectorCommand(id, institutionId);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Lista os setores de uma instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista de setores</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetSectorsByInstitutionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetSectorsByInstitutionResult> Get([FromRoute] Guid institutionId, [FromQuery] GetSectorsByInstitutionQuery query)
    {
        query.SetInstitutionId(institutionId);
        return await _requestBus.RequestAsync<GetSectorsByInstitutionQuery, GetSectorsByInstitutionResult>(query);
    }

    /// <summary>
    /// Obtém um setor por ID
    /// </summary>
    /// <param name="id">ID do setor</param>
    /// <returns>Dados do setor</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetSectorByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetSectorByIdResult> GetById([FromRoute] string id)
    {
        var query = new GetSectorByIdQuery(id);
        return await _requestBus.RequestAsync<GetSectorByIdQuery, GetSectorByIdResult>(query);
    }

    /// <summary>
    /// Lista as categorias de setores
    /// </summary>
    /// <returns>Lista de categorias</returns>
    [HttpGet("~/v{version:apiVersion}/institutions/sectors/categories")]
    [ProducesResponseType(typeof(GetSectorsCategoriesResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetSectorsCategoriesResult> GetCategories()
    {
        var query = new GetSectorsCategoriesQuery();
        return await _requestBus.RequestAsync<GetSectorsCategoriesQuery, GetSectorsCategoriesResult>(query);
    }
}