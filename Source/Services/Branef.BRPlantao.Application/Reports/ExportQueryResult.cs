using Conecti.Cqrs.Requests;

namespace Branef.BRPlantao.Application.Reports;

public record ExportQueryResult<TItem> : IRequestResult
{
    public IEnumerable<TItem> Items { get; init; } = [];
}
