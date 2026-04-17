using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.Application.UserDoctors.CommandHandlers;
using Branef.BRPlantao.Application.UserDoctors.QueryHandlers;
using Branef.BRPlantao.Application.Users.QueryHandlers;
using Branef.BRPlantao.SharedKernel.API;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Users;

/// <summary>
/// Gerenciamento de usuários médicos
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/user-doctors")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class UserDoctorsController(ICommandBus commandBus, IRequestBus requestBus) : BaseController
{
    private readonly ICommandBus _commandBus = commandBus;
    private readonly IRequestBus _requestBus = requestBus;

    #region getters

    /// <summary>
    /// Obtém os dados do médico autenticado
    /// </summary>
    /// <returns>Dados do médico</returns>
    [HttpGet]
    [ProducesResponseType(typeof(GetUserDoctorByIdResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetUserDoctorByIdResult>> GetAsync()
    {
        var result = await _requestBus.RequestAsync<GetUserDoctorByIdQuery, GetUserDoctorByIdResult>(
            new GetUserDoctorByIdQuery(KeycloakJwtHelper.GetCurrentUserId()));

        return Ok(result);
    }

    /// <summary>
    /// Obtém os dados do usuário médico autenticado
    /// </summary>
    /// <returns>Dados do usuário atual</returns>
    [HttpGet("current-user")]
    [ProducesResponseType(typeof(GetCurrentUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetCurrentUserResponse> GetCurrentUser()
    {
        var query = new GetCurrentUserQuery(KeycloakJwtHelper.GetCurrentUserId(), ApplicationTypeEnum.Doctor);
        return await _requestBus.RequestAsync<GetCurrentUserQuery, GetCurrentUserResponse>(query);
    }

    /// <summary>
    /// Busca médicos cadastrados no sistema pelo nome
    /// </summary>
    /// <param name="query">Parâmetros de busca e paginação</param>
    /// <returns>Lista paginada de médicos</returns>
    [HttpGet("search")]
    [ProducesResponseType(typeof(SearchUserDoctorsResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SearchUserDoctorsResult>> SearchAsync([FromQuery] SearchUserDoctorsQuery query)
    {
        var result = await _requestBus.RequestAsync<SearchUserDoctorsQuery, SearchUserDoctorsResult>(query);
        return Ok(result);
    }

    /// <summary>
    /// Lista os médicos plantonistas do mesmo turno do plantão passado como parâmetro
    /// </summary>
    /// <param name="dutyId">ID do plantão de referência</param>
    /// <returns>Lista de médicos plantonistas</returns>
    [HttpGet("duties/{dutyId}")]
    [ProducesResponseType(typeof(GetUserDoctorsByDutyShiftResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetUserDoctorsByDutyShiftResult>> GetByDutyShiftAsync(
        [FromRoute] Guid dutyId)
    {
        var result = await _requestBus.RequestAsync<GetUserDoctorsByDutyShiftQuery, GetUserDoctorsByDutyShiftResult>(
            new GetUserDoctorsByDutyShiftQuery(dutyId));

        return Ok(result);
    }

    #endregion

    #region setters

    /// <summary>
    /// Cria um novo usuário médico
    /// </summary>
    /// <param name="application">Tipo da aplicação</param>
    /// <param name="command">Dados do médico</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("{application}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateAsync([FromRoute] ApplicationTypeEnum application, [FromBody] CreateDoctorUserCommand command)
    {
        command.SetApplicationType(application);
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Adiciona um registro profissional ao médico
    /// </summary>
    /// <param name="command">Dados do registro profissional</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("add-professional-record")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AddProfessionalRecordAsync([FromBody] AddUserDoctorProfessionalRecordCommand command)
    {
        command.Id = KeycloakJwtHelper.GetCurrentUserId();
        await _commandBus.SendAsync(command);

        return Ok();
    }

    /// <summary>
    /// Atualiza os dados do médico autenticado
    /// </summary>
    /// <param name="command">Dados atualizados do médico</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateAsync([FromBody] UpdateUserDoctorCommand command)
    {
        command.Id = KeycloakJwtHelper.GetCurrentUserId();
        await _commandBus.SendAsync(command);
        return Ok();
    }

    /// <summary>
    /// Atualiza o registro profissional do médico
    /// </summary>
    /// <param name="command">Dados atualizados do registro</param>
    /// <returns>Resultado da operação</returns>
    [HttpPatch("update-professional-record")]
    [Authorize(Policy = "BranefPolicy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfessionalRecordAsync([FromBody] UpdateUserDoctorProfessionalRecordCommand command)
    {
        command.Id = KeycloakJwtHelper.GetCurrentUserId();
        await _commandBus.SendAsync(command);

        return Ok();
    }

    #endregion

}
