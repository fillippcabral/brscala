using Branef.BRPlantao.Application.Shifts.CommandHandlers;
using Branef.BRPlantao.Application.Shifts.QueryHandlers;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.API;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Institutions;

/// <summary>
/// Gerenciamento de turnos de uma instituição
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/institutions/{institutionId}/shifts")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class ShiftsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Cria um novo turno na instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="command">Dados do turno</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromRoute] Guid institutionId, [FromBody] CreateShiftCommand command)
    {
        command.SetInstitutionId(institutionId);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Atualiza um turno
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID do turno</param>
    /// <param name="command">Dados atualizados</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update([FromRoute] Guid institutionId, [FromRoute] Guid id, [FromBody] UpdateShiftCommand command)
    {
        command.SetInstitutionId(institutionId);
        command.SetShiftId(id);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove um turno
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="id">ID do turno</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Remove([FromRoute] Guid institutionId, [FromRoute] Guid id)
    {
        var command = new RemoveShiftCommand(id, institutionId);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Lista os turnos de uma instituição
    /// </summary>
    /// <param name="institutionId">ID da instituição</param>
    /// <param name="request">Filtros de busca</param>
    /// <returns>Lista de turnos</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetShiftsByInstitutionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetShiftsByInstitutionResult> Get([FromRoute] Guid institutionId, [FromQuery] GetShiftsByInstitutionRequest request)
    {
        var query = new GetShiftsByInstitutionQuery
        {
            InstitutionId = institutionId,
            Page = request.Page,
            PageSize = request.PageSize,
            OrderBy = request.OrderBy,
            OrderByDirection = request.OrderByDirection
        };

        return await _requestBus.RequestAsync<GetShiftsByInstitutionQuery, GetShiftsByInstitutionResult>(query);
    }

    /// <summary>
    /// Obtém um turno por ID
    /// </summary>
    /// <param name="id">ID do turno</param>
    /// <returns>Dados do turno</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetShiftByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetShiftByIdResult> GetById([FromRoute] Guid id)
    {
        var query = new GetShiftByIdQuery(id);
        return await _requestBus.RequestAsync<GetShiftByIdQuery, GetShiftByIdResult>(query);
    }
}