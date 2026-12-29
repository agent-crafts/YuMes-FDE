namespace YuMes.Web.Consts;

internal static class ToolControllerMessages
{
    public const string Changed = "Tool changed concurrently. Reload and retry.";
    public const string AssignedToAgents = "This tool is assigned to agents and cannot be deleted. Disable it for each agent instead.";
    public const string Deleted = "Tool deleted.";
    public const string ToolsUnavailableAlreadyRegistered = "Tools are unavailable or already registered.";
    public const string NativeToolsRegistered = "Native tools registered.";
    public const string PermissionsChangedConcurrentlyReloadRetry = "Permissions changed concurrently. Reload and retry.";
    public const string UserPermissionsSaved = "User permissions saved.";
    public const string ToolDisplayNameSaved = "Tool display name saved.";
    public const string EnterValidDisplayName = "Enter a valid display name.";
}
