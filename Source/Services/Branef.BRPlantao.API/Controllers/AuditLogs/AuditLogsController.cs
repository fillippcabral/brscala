using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.AuditLogs;
using Branef.BRPlantao.Application.AuditLogs.CommandHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.AuditLogs
{
    /// <summary>
    /// Gerenciamento dos audit logs
    /// </summary>
    [ApiController]
    [Authorize(Policy = "BranefPolicy")]
    [ApiVersion("1.0")]
    [Route("v{version:apiVersion}/audit-logs")]
    [EnableRateLimiting("ApiPolicy")]
    [Produces("application/json")]
    public class AuditLogsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
    {
        private readonly ICommandBus _commandBus = commandBus;
        private readonly IRequestBus _requestBus = requestBus;

        /// <summary>
        /// Obtém a listagem dos logs do sistema.
        /// </summary>
        /// <returns>Listagem de audit logs.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(GetAuditLogsResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GetAuditLogsResult>> GetAsync([FromQuery] GetAuditLogsQuery query)
        {
            var result = await _requestBus.RequestAsync<GetAuditLogsQuery, GetAuditLogsResult>(query);

            return Ok(result);
        }

        /// <summary>
        /// Solicita exportação dos logs de auditoria
        /// </summary>
        /// <param name="request">Filtros de data</param>
        [HttpPost("export")]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ExportAsync([FromBody] ExportAuditLogsRequest request)
        {
            var command = new ExportAuditLogsCommand
            {
                InstitutionId = request.InstitutionId,
                RequestUserAuthenticatorId = KeycloakJwtHelper.GetCurrentUserId(),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
            };

            await _commandBus.SendAsync(command);
            return Accepted(new { id = command.Id });
        }
    }
}
