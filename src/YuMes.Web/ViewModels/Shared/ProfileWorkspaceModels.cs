namespace YuMes.Web.ViewModels.Shared;

public sealed record ProfileIdentityModel(string Id, string Name, string Type, string Icon);
public sealed record ProfileSectionHeadingModel(string Id, string Title, string? Description = null);
