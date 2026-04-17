using Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;
using Branef.BRPlantao.Application.DutyDefinitions.QueryHandlers;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.SharedKernel.API;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.DutyDefinitions
{
    /// <summary>
    /// Gerenciamento de definições de plantões
    /// </summary>
    [ApiController]
    [Authorize(Policy = "BranefPolicy")]
    [ApiVersion("1.0")]
    [Route("v{version:apiVersion}/duty-definitions")]
    [EnableRateLimiting("ApiPolicy")]
    [Produces("application/json")]
    public class DutyDefinitionsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
    {
        private readonly ICommandBus _commandBus = commandBus;
        private readonly IRequestBus _requestBus = requestBus;

        #region getters

        /// <summary>
        /// Obtém uma definição de plantão por ID
        /// </summary>
        /// <param name="id">ID da definição</param>
        /// <returns>Dados da definição</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GetDutyDefinitionByIdResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GetDutyDefinitionByIdResult>> GetByIdAsync([FromRoute] Guid id)
        {
            var result = await _requestBus.RequestAsync<GetDutyDefinitionByIdQuery, GetDutyDefinitionByIdResult>
                (new GetDutyDefinitionByIdQuery { Id = id });

            return Ok(result);
        }

        /// <summary>
        /// Lista as definições de plantão ativas de uma instituição
        /// </summary>
        /// <param name="institutionId">ID da instituição</param>
        /// <param name="query">Filtros de busca</param>
        /// <returns>Lista de definições ativas</returns>
        [HttpGet("institution/{institutionId}")]
        [ProducesResponseType(typeof(GetActiveDutyDefinitionsByInstitutionIdResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GetActiveDutyDefinitionsByInstitutionIdResult>> GetActiveDefinitionsByInstitutionIdAsync(
            [FromRoute] Guid institutionId, [FromQuery] GetActiveDutyDefinitionsByInstitutionIdQuery query)
        {
            query.InstitutionId = institutionId;
            var result = await _requestBus.RequestAsync<GetActiveDutyDefinitionsByInstitutionIdQuery, GetActiveDutyDefinitionsByInstitutionIdResult>(query);

            return Ok(result);
        }

        #endregion

        #region setters

        /// <summary>
        /// Cria uma nova definição de plantão
        /// </summary>
        /// <param name="institutionId">ID da instituição</param>
        /// <param name="command">Dados da definição</param>
        /// <returns>Resultado da operação</returns>
        [HttpPost("{institutionId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateAsync([FromRoute] Guid institutionId, [FromBody] CreateDutyDefinitionCommand command)
        {
            command.SetInstitutionId(institutionId);
            await _commandBus.SendAsync(command);

            return Ok();
        }

        /// <summary>
        /// Atualiza uma definição de plantão
        /// </summary>
        /// <param name="id">ID da definição</param>
        /// <param name="command">Dados atualizados</param>
        /// <returns>Resultado da operação</returns>
        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid id, [FromBody] UpdateDutyDefinitionCommand command)
        {
            command.SetId(id);
            await _commandBus.SendAsync(command);

            return Ok();
        }

        /// <summary>
        /// Desativa uma definição de plantão
        /// </summary>
        /// <param name="id">ID da definição</param>
        /// <returns>Resultado da operação</returns>
        [HttpPatch("{id}/deactivate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeactivateAsync([FromRoute] Guid id)
        {
            await _commandBus.SendAsync(new DeactivateDutyDefinitionCommand { Id = id });

            return Ok();
        }

        #endregion
    }
}
