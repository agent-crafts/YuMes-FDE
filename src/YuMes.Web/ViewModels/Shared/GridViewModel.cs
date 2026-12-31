using YuMes.Domain.Queries;

namespace YuMes.Web.ViewModels.Shared;

public sealed record GridColumn(string Label, string? SortKey = null);
public sealed record GridViewModel(string Url, string HeadingId, string Search, string SearchPlaceholder,
    string Sort, bool Descending, PageInfo? Pagination, IReadOnlyList<GridColumn> Columns,
    string RowsPartial, object Rows, bool SearchEnabled = true, bool SortingEnabled = true, bool PaginationEnabled = true, bool RowsAreIndividual = false)
{
    public static GridViewModel ForCatalog(string headingId, string[] columns, string rowsPartial, IEnumerable<object> rows)
    {
        return new GridViewModel("", headingId, "", "", "", false, null,
            columns.Select(label => new GridColumn(label)).ToArray(), rowsPartial, rows.ToArray(),
            SearchEnabled: false, SortingEnabled: false, PaginationEnabled: false, RowsAreIndividual: true);
    }

    public int Page => Pagination?.Page ?? 1;
    public int Total => Pagination?.Total ?? (Rows as object[])?.Length ?? 0;
    public int LastPage => Pagination?.LastPage ?? 1;
    public int FirstRow => Pagination?.FirstRow ?? (Total > 0 ? 1 : 0);
    public int LastRow => Pagination?.LastRow ?? Total;

    public IEnumerable<int> VisiblePages()
    {
        if (LastPage <= 7) return Enumerable.Range(1, LastPage);
        return new[] { 1, Math.Max(2, Page - 1), Page, (int)Math.Min(LastPage, (long)Page + 1), LastPage }
            .Distinct().Order();
    }
}