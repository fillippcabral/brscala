using Branef.BRPlantao.Application.DutySchedules.CommandHandlers;
using Branef.BRPlantao.Application.DutySchedules.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.DutySchedules
{
    /// <summary>
    /// Gerenciamento de escalas de plantões
    /// </summary>
    [ApiController]
    [Authorize(Policy = "BranefPolicy")]
    [ApiVersion("1.0")]
    [Route("v{version:apiVersion}/duty-schedules")]
    [EnableRateLimiting("ApiPolicy")]
    [Produces("application/json")]
    public class DutySchedulesController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
    {
        private readonly ICommandBus _commandBus = commandBus;
        private readonly IRequestBus _requestBus = requestBus;

        /// <summary>
        /// Obtém a escala de plantões de uma instituição
        /// </summary>
        /// <param name="institutionId">ID da instituição</param>
        /// <param name="query">Filtros de busca</param>
        /// <returns>Escala de plantões</returns>
        [HttpGet("{institutionId}")]
        [ProducesResponseType(typeof(GetDutyScheduleByInstitutionIdResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GetDutyScheduleByInstitutionIdResult>> GetByInstitutionIdAsync([FromRoute] Guid institutionId,
            [FromQuery] GetDutyScheduleByInstitutionIdQuery query)
        {
            query.SetId(institutionId);

            var result = await _requestBus.RequestAsync<GetDutyScheduleByInstitutionIdQuery, GetDutyScheduleByInstitutionIdResult>(query);
            return Ok(result);
        }


        /// <summary>
        /// Obtém o resumo (mês e ano) das próximas escalas de um setor
        /// </summary>
        /// <param name="sectorId">ID do setor</param>
        /// <returns>Resumo das próximas escalas</returns>
        [HttpGet("{sectorId}/upcoming-summaries")]
        [ProducesResponseType(typeof(GetUpcomingDutyScheduleSummariesResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GetUpcomingDutyScheduleSummariesResult>> GetUpcomingSummariesAsync(
            [FromRoute] Guid sectorId)
        {
            var result = await _requestBus.RequestAsync<GetUpcomingDutyScheduleSummariesQuery, GetUpcomingDutyScheduleSummariesResult>(
                new GetUpcomingDutyScheduleSummariesQuery(sectorId));

            return Ok(result);
        }

        /// <summary>
        /// Endpoint interno para criar uma nova escala de plantões
        /// </summary>
        /// <param name="institutionId">ID da instituição</param>
        /// <param name="command">Dados da escala</param>
        /// <returns>Resultado da operação</returns>
        [HttpPost("{institutionId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateAsync([FromRoute] Guid institutionId,
            [FromBody] CreateDutyScheduleCommand command)
        {
            command.SetInstitutionId(institutionId);

            await _commandBus.SendAsync(command);
            return Ok();
        }
    }
}
