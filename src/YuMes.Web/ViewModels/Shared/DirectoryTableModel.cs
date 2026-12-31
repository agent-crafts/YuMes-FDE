namespace YuMes.Web.ViewModels.Shared;

public sealed record DirectoryNameModel(string Name, string Url, string IconPartial, string Icon, string? Subtitle = null, string? Tooltip = null);

public sealed record DirectoryHeadingModel(string Id, string Title, string Section, string Description);
