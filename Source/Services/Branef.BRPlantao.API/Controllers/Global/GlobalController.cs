using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.API;
using Branef.BRPlantao.SharedKernel.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Global;

/// <summary>
/// Endpoints globais para listagem de enums e valores de referência
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class GlobalController : BaseController
{
    /// <summary>
    /// Lista os tipos de registro profissional de um médico
    /// </summary>
    /// <returns>Lista de tipos de registro profissional</returns>
    [HttpGet("user-doctors/professional-record-types")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<ProfessionalRecordTypeEnum>> GetProfessionalRecordTypes()
    {
        var types = Enum.GetValues<ProfessionalRecordTypeEnum>()
            .Select(en => new { Value = en, Description = en.GetDescription() });

        return Ok(types);
    }

    /// <summary>
    /// Lista os status de candidatura a um anúncio de plantão
    /// </summary>
    /// <returns>Lista de status disponíveis</returns>
    [HttpGet("duty-announcements/applications/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<DutyApplicationStatusEnum>> GetApplicationStatus()
    {
        var types = Enum.GetValues<DutyApplicationStatusEnum>()
            .Select(en => new { Value = en, Description = en.GetDescription() });

        return Ok(types);
    }

    /// <summary>
    /// Lista os status de anúncio de plantão
    /// </summary>
    /// <returns>Lista de status disponíveis</returns>
    [HttpGet("duty-announcements/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<DutyAnnouncementStatusEnum>> GetDutyAnnouncementsStatus()
    {
        var types = Enum.GetValues<DutyAnnouncementStatusEnum>()
            .Select(en => new { Value = en, Description = en.GetDescription() });

        return Ok(types);
    }

    /// <summary>
    /// Lista os tipos de destino de anúncio
    /// </summary>
    /// <returns>Lista de tipos de destino</returns>
    [HttpGet("duty-announcements/target-types")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<DutyAnnouncementTargetTypeEnum>> GetTargetTypes()
    {
        var types = Enum.GetValues<DutyAnnouncementTargetTypeEnum>()
            .Select(en => new { Value = en, Description = en.GetDescription() });

        return Ok(types);
    }

    /// <summary>
    /// Lista os status de médico alvo
    /// </summary>
    /// <returns>Lista de status de médico alvo</returns>
    [HttpGet("duty-announcements/target-doctor-status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<TargetDoctorStatusEnum>> GetTargetDoctorStatus()
    {
        var types = Enum.GetValues<TargetDoctorStatusEnum>()
            .Select(en => new { Value = en, Description = en.GetDescription() });

        return Ok(types);
    }

    /// <summary>
    /// Lista as cores padrão disponíveis para turnos
    /// </summary>
    /// <returns>Lista de cores com nome e código hexadecimal</returns>
    [HttpGet("institutions/shifts/default-colors")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<ShiftDefaultColorsEnum>>> GetDefaultColors()
    {
        var colors = Enum.GetValues<ShiftDefaultColorsEnum>()
            .Select(en => new { Name = en.ToString(), HexCode = en.GetDescription() });

        return Ok(colors);
    }

    /// <summary>
    /// Lista os tipos de atribuição de médico
    /// </summary>
    /// <returns>Lista de tipos de atribuição</returns>
    [HttpGet("duty-schedules/duties/doctor-assignment-types")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<DutyDoctorAssignmentTypeEnum>> GetDoctorAssignmentTypes()
    {
        var types = Enum.GetValues<DutyDoctorAssignmentTypeEnum>()
            .Select(en => new { Value = en, Description = en.GetDescription() });

        return Ok(types);
    }

    /// <summary>
    /// Lista os status de plantão
    /// </summary>
    /// <returns>Lista de status disponíveis</returns>
    [HttpGet("duty-schedules/duties/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<DutyStatusEnum>> GetDutyScheduleStatus()
    {
        var types = Enum.GetValues<DutyStatusEnum>()
            .Select(en => new { Value = en, Description = en.GetDescription() });

        return Ok(types);
    }

    /// <summary>
    /// Lista os tipos de definição de plantão
    /// </summary>
    /// <returns>Lista de tipos disponíveis</returns>
    [HttpGet("duty-definitions/types")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<DutyDefinitionTypeEnum>> GetTypes()
    {
        var types = Enum.GetValues<DutyDefinitionTypeEnum>()
            .Select(en => new { Value = en, Description = en.GetDescription() });

        return Ok(types);
    }
}
