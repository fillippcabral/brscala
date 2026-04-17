using Branef.BRPlantao.Application.Dashboard;
using Branef.BRPlantao.SharedKernel.API;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Branef.BRPlantao.API.Controllers.Dashboard;

/// <summary>
/// Dashboard geral da plataforma
/// </summary>
[ApiController]
[Authorize(Policy = "BranefPolicy")]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/dashboard")]
[EnableRateLimiting("ApiPolicy")]
[Produces("application/json")]
public class DashboardController(IRequestBus requestBus) : BaseController
{
    private readonly IRequestBus _requestBus = requestBus;

    /// <summary>
    /// Resumo de instituições (totais e distribuição por tipo)
    /// </summary>
    [HttpGet("institutions/summary")]
    [ProducesResponseType(typeof(GetInstitutionsSummaryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetInstitutionsSummaryResult> GetInstitutionsSummary([FromQuery] GetInstitutionsSummaryQuery query)
        => await _requestBus.RequestAsync<GetInstitutionsSummaryQuery, GetInstitutionsSummaryResult>(query);

    /// <summary>
    /// Crescimento de instituições cadastradas no período
    /// </summary>
    [HttpGet("institutions/growth")]
    [ProducesResponseType(typeof(GetInstitutionsGrowthResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetInstitutionsGrowthResult> GetInstitutionsGrowth([FromQuery] GetInstitutionsGrowthQuery query)
        => await _requestBus.RequestAsync<GetInstitutionsGrowthQuery, GetInstitutionsGrowthResult>(query);

    /// <summary>
    /// KPIs de médicos e usuários no período
    /// </summary>
    [HttpGet("metrics")]
    [ProducesResponseType(typeof(GetDashboardMetricsResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetDashboardMetricsResult> GetMetrics([FromQuery] GetDashboardMetricsQuery query)
        => await _requestBus.RequestAsync<GetDashboardMetricsQuery, GetDashboardMetricsResult>(query);

    /// <summary>
    /// Resumo da unidade (KPIs, top 5 setores, crescimento de médicos vinculados)
    /// </summary>
    [HttpGet("unit/summary")]
    [ProducesResponseType(typeof(GetUnitSummaryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetUnitSummaryResult> GetUnitSummary([FromQuery] GetUnitSummaryQuery query)
        => await _requestBus.RequestAsync<GetUnitSummaryQuery, GetUnitSummaryResult>(query);

    /// <summary>
    /// Resumo do setor (KPIs de plantões, déficit por especialidade, tipo de plantonistas)
    /// </summary>
    [HttpGet("sector/summary")]
    [ProducesResponseType(typeof(GetSectorSummaryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetSectorSummaryResult> GetSectorSummary([FromQuery] GetSectorSummaryQuery query)
        => await _requestBus.RequestAsync<GetSectorSummaryQuery, GetSectorSummaryResult>(query);

    /// <summary>
    /// Lista setores de uma instituição para o seletor do dashboard
    /// </summary>
    [HttpGet("sectors")]
    [ProducesResponseType(typeof(GetDashboardSectorsResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetDashboardSectorsResult> GetSectors([FromQuery] GetDashboardSectorsQuery query)
        => await _requestBus.RequestAsync<GetDashboardSectorsQuery, GetDashboardSectorsResult>(query);
}
