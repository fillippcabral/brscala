using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Branef.BRPlantao.Application.Common;

public abstract record PaginationCriteriaRecordModel
{
    private readonly int _page = 1;
    private readonly int _pageSize = 20;

    public int Page
    {
        get => _page;
        init => _page = (value <= 0) ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = (value <= 0) ? 20 : value;
    }

    [BindNever]
    public int FirstResult => (Page - 1) * PageSize + 1;

    [BindNever]
    public int LastResult => Page * PageSize;
}