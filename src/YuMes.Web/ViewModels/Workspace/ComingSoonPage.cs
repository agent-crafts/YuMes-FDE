namespace YuMes.Web.ViewModels.Workspace;

public sealed record ComingSoonPage(
    string Title,
    string Icon,
    string Description,
    IReadOnlyList<string> PlannedCapabilities);
