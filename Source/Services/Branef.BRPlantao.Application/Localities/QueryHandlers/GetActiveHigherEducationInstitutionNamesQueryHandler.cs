using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Integration.Emec.Services;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;

namespace Branef.BRPlantao.Application.Localities.QueryHandlers;

public class GetActiveHigherEducationInstitutionNamesQueryHandler(
    IGetHigherEducationDataService getHigherEducationDataService)
    : IRequestHandler<GetActiveHigherEducationInstitutionNamesQuery, GetActiveHigherEducationInstitutionNamesResult>
{
    private readonly IGetHigherEducationDataService _getHigherEducationDataService = getHigherEducationDataService;

    public async Task<GetActiveHigherEducationInstitutionNamesResult> HandleAsync(GetActiveHigherEducationInstitutionNamesQuery query)
    {
        var higherEducationInstitutions = await _getHigherEducationDataService.GetActiveHigherEducationInstitutionsAsync();

        var names = higherEducationInstitutions.Select(u => u.Name).OrderBy(n => n).ToList();

        if (!string.IsNullOrWhiteSpace(query.SearchInput))
            names = [.. names.Where(n => n.Contains(query.SearchInput, StringComparison.OrdinalIgnoreCase))];

        var totalCount = names.Count;
        var pagedNames = names
            .Skip(query.FirstResult - 1)
            .Take(query.PageSize)
            .ToList();

        var result = new GetActiveHigherEducationInstitutionNamesResult(pagedNames)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / query.PageSize)
        };

        return result;
    }
}

public class GetActiveHigherEducationInstitutionNamesResult : PartialCollection<string>, IRequestResult
{
    public GetActiveHigherEducationInstitutionNamesResult() { }

    public GetActiveHigherEducationInstitutionNamesResult(IEnumerable<string> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetActiveHigherEducationInstitutionNamesQuery : PaginationCriteriaRecordModel, IRequest<GetActiveHigherEducationInstitutionNamesResult>
{
    public string? SearchInput { get => _searchInput; init => _searchInput = value?.Trim(); }

    #region backing fields

    private string? _searchInput;

    #endregion
}
