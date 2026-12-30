namespace YuMes.Web.ViewModels.Shared;

public sealed record DirectoryTableModel(
    string HeadingId,
    IReadOnlyList<string> Columns,
    string RowPartial,
    IEnumerable<object> Rows,
    string? TableId = null);
