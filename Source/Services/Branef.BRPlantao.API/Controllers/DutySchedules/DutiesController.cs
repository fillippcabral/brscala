using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.Duties.CommandHandlers;
using Branef.BRPlantao.Application.Duties.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.DutySchedules
{
    /// <summary>
    /// Gerenciamento de plantões dentro de uma escala
    /// </summary>
    [ApiController]
    [Authorize(Policy = "BranefPolicy")]
    [ApiVersion("1.0")]
    [Route("v{version:apiVersion}/duty-schedules/{scheduleId}/duties")]
    [EnableRateLimiting("ApiPolicy")]
    [Produces("application/json")]
    public class DutiesController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
    {
        private readonly ICommandBus _commandBus = commandBus;
        private readonly IRequestBus _requestBus = requestBus;

        #region getters

        /// <summary>
        /// Obtém um plantão por ID
        /// </summary>
        /// <param name="scheduleId">ID da escala</param>
        /// <param name="id">ID do plantão</param>
        /// <returns>Dados do plantão</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GetDutyByIdResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GetDutyByIdResult>> GetByIdAsync([FromRoute] Guid scheduleId, [FromRoute] Guid id)
        {
            var result = await _requestBus.RequestAsync<GetDutyByIdQuery, GetDutyByIdResult>(
                new GetDutyByIdQuery { Id = id, ScheduleId = scheduleId });

            return Ok(result);
        }

        /// <summary>
        /// Obtém uma lista de plantões de uma escala
        /// </summary>
        /// <param name="scheduleId">ID da escala</param>
        /// <param name="query">Filtros de paginação</param>
        /// <returns>Lista de plantões</returns>
        [HttpGet]
        [ProducesResponseType(typeof(GetDutiesResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GetDutiesResult>> GetAsync([FromRoute] Guid scheduleId,
            [FromQuery] GetDutiesQuery query)
        {
            var result = await _requestBus.RequestAsync<GetDutiesQuery, GetDutiesResult>(
                query with { ScheduleId = scheduleId });

            return Ok(result);
        }

        /// <summary>
        /// Obtém o resumo de um plantão por seu ID
        /// </summary>
        /// <param name="scheduleId">ID da escala</param>
        /// <param name="id">ID do plantão</param>
        /// <param name="query">Filtros da listagem</param>
        /// <returns>Resumo dos dados do plantão</returns>
        [HttpGet("{id}/summary")]
        [ProducesResponseType(typeof(GetDutySummaryByIdResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GetDutySummaryByIdResult>> GetSummaryByIdAsync(
            [FromRoute] Guid scheduleId, [FromRoute] Guid id, [FromQuery] GetDutySummaryByIdQuery query)
        {
            query.SetIds(scheduleId, id);
            var result = await _requestBus.RequestAsync<GetDutySummaryByIdQuery, GetDutySummaryByIdResult>(query);

            return Ok(result);
        }

        #endregion

        #region setters

        /// <summary>
        /// Atribui um médico diarista ao plantão
        /// </summary>
        /// <param name="scheduleId">ID da escala</param>
        /// <param name="id">ID do plantão</param>
        /// <param name="command">Dados da atribuição</param>
        /// <returns>Resultado da operação</returns>
        [HttpPatch("{id}/assign-by-day-doctor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AssignByDayDoctorAsync([FromRoute] Guid scheduleId, [FromRoute] Guid id,
            [FromBody] AssignDutyByDayDoctorCommand command)
        {
            command.SetIds(scheduleId, id);

            await _commandBus.SendAsync(command);
            return Ok();
        }

        /// <summary>
        /// Atribui um médico fixo ao plantão
        /// </summary>
        /// <param name="scheduleId">ID da escala</param>
        /// <param name="id">ID do plantão</param>
        /// <param name="command">Dados da atribuição</param>
        /// <returns>Resultado da operação</returns>
        [HttpPatch("{id}/assign-fixed-doctor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AssignFixedDoctorAsync([FromRoute] Guid scheduleId, [FromRoute] Guid id,
            [FromBody] AssignDutyFixedDoctorCommand command)
        {
            command.SetIds(scheduleId, id);

            await _commandBus.SendAsync(command);
            return Ok();
        }

        /// <summary>
        /// Atualiza a atribuição fixa de um plantão
        /// </summary>
        /// <param name="scheduleId">ID da escala</param>
        /// <param name="id">ID do plantão</param>
        /// <param name="command">Dados atualizados</param>
        /// <returns>Resultado da operação</returns>
        [HttpPatch("{id}/update-fixed-assignment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateFixedAssignment([FromRoute] Guid scheduleId, [FromRoute] Guid id,
            [FromBody] UpdateDutyFixedAssignmentCommand command)
        {
            command.SetIds(scheduleId, id);

            await _commandBus.SendAsync(command);
            return Ok();
        }

        /// <summary>
        /// Remove a atribuição de médico de um plantão
        /// </summary>
        /// <param name="scheduleId">ID da escala</param>
        /// <param name="id">ID do plantão</param>
        /// <returns>Resultado da operação</returns>
        [HttpPatch("{id}/unassign-doctor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UnassignDoctorAsync([FromRoute] Guid scheduleId, [FromRoute] Guid id)
        {
            await _commandBus.SendAsync(new UnassignDutyDoctorCommand { ScheduleId = scheduleId, Id = id });
            return Ok();
        }

        /// <summary>
        /// Remove a atribuição de médico de plantões recorrentes
        /// </summary>
        /// <param name="scheduleId">ID da escala</param>
        /// <param name="id">ID do plantão</param>
        /// <param name="command">Dados da remoção</param>
        /// <returns>Resultado da operação</returns>
        [HttpPatch("{id}/unassign-recurrence-doctor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UnassignRecurrenceDoctorAsync([FromRoute] Guid scheduleId, [FromRoute] Guid id,
            [FromBody] UnassignDutiesDoctorCommand command)
        {
            command.SetIds(scheduleId, id);

            await _commandBus.SendAsync(command);
            return Ok();
        }

        /// <summary>
        /// Atualiza o status de bloqueio de um plantão
        /// </summary>
        /// <param name="scheduleId">ID da escala</param>
        /// <param name="id">ID do plantão</param>
        /// <param name="command">Status de bloqueio</param>
        /// <returns>Resultado da operação</returns>
        [HttpPatch("{id}/blocked-status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateBlockedStatusAsync([FromRoute] Guid scheduleId, [FromRoute] Guid id,
            [FromBody] UpdateDutyBlockedStatusCommand command)
        {
            command.SetIds(scheduleId, id);

            await _commandBus.SendAsync(command);
            return Ok();
        }

        #endregion

    }
}
