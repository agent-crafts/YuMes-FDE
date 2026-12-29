namespace YuMes.Web.Controllers;

internal static class ToolControllerMessages
{
    public const string Changed = "Tool changed concurrently. Reload and retry.";
    public const string AssignedToAgents = "This tool is assigned to agents and cannot be deleted. Disable it for each agent instead.";
    public const string Deleted = "Tool deleted.";
}
