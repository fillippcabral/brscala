using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.Institutions.CommandHandlers;
using Branef.BRPlantao.Application.Institutions.Commands;
using Branef.BRPlantao.Application.Institutions.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Institutions;

/// <summary>
/// Gerenciamento de instituições
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/institutions")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class InstitutionsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Cria uma nova instituição
    /// </summary>
    /// <param name="command">Dados da instituição</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateInstitutionCommand command)
    {
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Lista as instituições
    /// </summary>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista de instituições</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetInstitutionsResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetInstitutionsResult> Get([FromQuery] GetInstitutionsQuery query)
        => await _requestBus.RequestAsync<GetInstitutionsQuery, GetInstitutionsResult>(query);

    /// <summary>
    /// Obtém uma instituição por ID
    /// </summary>
    /// <param name="id">ID da instituição</param>
    /// <returns>Dados da instituição</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetInstitutionByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetInstitutionByIdResult> GetById([FromRoute] string id)
    {
        var query = new GetInstitutionByIdQuery(id);
        return await _requestBus.RequestAsync<GetInstitutionByIdQuery, GetInstitutionByIdResult>(query);
    }

    /// <summary>
    /// Lista as instituições vinculadas ao médico autenticado
    /// </summary>
    /// <returns>Lista de instituições vinculadas ao médico</returns>
    [HttpGet("doctor-institutions")]
    [ProducesResponseType(typeof(GetInstitutionsByDoctorIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetInstitutionsByDoctorIdResult>> GetByDoctorIdAsync()
    {
        var result = await _requestBus.RequestAsync<GetInstitutionsByDoctorIdQuery, GetInstitutionsByDoctorIdResult>(
            new GetInstitutionsByDoctorIdQuery(KeycloakJwtHelper.GetCurrentUserId()));

        return Ok(result);
    }

    /// <summary>
    /// Obtém os detalhes de uma instituição vinculada ao médico autenticado
    /// </summary>
    /// <param name="id">ID da instituição</param>
    /// <returns>Detalhes da instituição vinculada ao médico</returns>
    [HttpGet("{id}/doctor-institution-details")]
    [ProducesResponseType(typeof(GetInstitutionDetailsByDoctorIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetInstitutionDetailsByDoctorIdResult>> GetDetailsByDoctorIdAsync(
        [FromRoute] Guid id)
    {
        var result = await _requestBus.RequestAsync<GetInstitutionDetailsByDoctorIdQuery, GetInstitutionDetailsByDoctorIdResult>(
            new GetInstitutionDetailsByDoctorIdQuery(KeycloakJwtHelper.GetCurrentUserId(), id));

        return Ok(result);
    }

    /// <summary>
    /// Atualiza uma instituição
    /// </summary>
    /// <param name="id">ID da instituição</param>
    /// <param name="command">Dados atualizados</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateInstitutionCommand command)
    {
        command.SetId(id);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Ativa ou desativa uma instituição
    /// </summary>
    /// <param name="id">ID da instituição</param>
    /// <param name="request">Status de ativação</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{id}/activate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Activate([FromRoute] Guid id, [FromBody] ActivateInstitutionRequest request)
    {
        var command = new ActivateInstitutionCommand { Id = id, Active = request.Active };
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Remove uma instituição
    /// </summary>
    /// <param name="id">ID da instituição</param>
    /// <returns>Resultado da operação</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Remove([FromRoute] Guid id)
    {
        await _commandBus.SendAsync(new RemoveInstitutionCommand(id));
        return Ok();
    }

    /// <summary>
    /// Atualiza o responsável de uma instituição
    /// </summary>
    /// <param name="id">ID da instituição</param>
    /// <param name="command">Dados do responsável</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("{id}/update-responsible")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateResposible([FromRoute] Guid id, [FromBody] UpdateInstitutionResposibleCommand command)
    {
        command.SetId(id);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Obtém o responsável de uma instituição
    /// </summary>
    /// <param name="id">ID da instituição</param>
    /// <returns>Dados do responsável</returns>
    [HttpGet("{id}/responsible")]
    [ProducesResponseType(typeof(GetResponsibleInstitutionByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetResponsibleInstitutionByIdResponse> GetResponsible([FromRoute] Guid id)
    {
        var query = new GetResponsibleInstitutionByIdQuery(id);
        return await _requestBus.RequestAsync<GetResponsibleInstitutionByIdQuery, GetResponsibleInstitutionByIdResponse>(query);
    }

    /// <summary>
    /// Lista as unidades de uma instituição
    /// </summary>
    /// <param name="id">ID da instituição</param>
    /// <param name="query">Filtros de busca</param>
    /// <returns>Lista de unidades</returns>
    [HttpGet("{id}/units")]
    [ProducesResponseType(typeof(GetUnitsByInstitutionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetUnitsByInstitutionResult> GetUnitsByInstitutionAsync([FromRoute] Guid id, [FromQuery] GetUnitsByInstitutionQuery query)
    {
        query.SetInstitutionId(id);
        return await _requestBus.RequestAsync<GetUnitsByInstitutionQuery, GetUnitsByInstitutionResult>(query);
    }

    /// <summary>
    /// Lista as unidades vinculadas a um usuário de instituição
    /// </summary>
    /// <param name="userInstitutionId">ID do usuário</param>
    /// <param name="institutionId">ID da instituição gestora</param>
    /// <returns>Lista paginada de unidades do usuário</returns>
    [HttpGet("{institutionId}/user-units/{userInstitutionId}/")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(typeof(GetUserInstitutionUnitiesByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetUserInstitutionUnitiesByIdResult> GetUnitiesByUserInstitutionIdAsync([FromRoute] string userInstitutionId, [FromRoute] Guid institutionId)
    {
        var query = new GetUserInstitutionUnitiesByIdQuery(userInstitutionId, institutionId);
        return await _requestBus.RequestAsync<GetUserInstitutionUnitiesByIdQuery, GetUserInstitutionUnitiesByIdResult>(query);
    }
}