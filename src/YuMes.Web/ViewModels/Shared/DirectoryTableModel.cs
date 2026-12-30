namespace YuMes.Web.ViewModels.Shared;

public sealed record DirectoryTableModel(
    string HeadingId,
    IReadOnlyList<string> Columns,
    string RowPartial,
    IEnumerable<object> Rows,
    string? TableId = null);

public sealed record DirectoryNameModel(string Name, string Url, string IconPartial, string Icon, string? Subtitle = null, string? Tooltip = null);

public sealed record DirectoryHeadingModel(string Id, string Title, string Section, string Description);
