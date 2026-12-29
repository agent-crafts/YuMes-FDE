namespace YuMes.Domain.Consts;

internal static class TeamMemberMessages
{
    public const string ProjectChanged = "Project cannot be changed.";
    public const string InactiveTeamMemberUpdated = "An inactive team member cannot be updated.";
    public const string InactiveTeamMemberChangeReporting = "An inactive team member cannot change reporting lines.";
    public const string ReportingLinesContainCycles = "Reporting lines cannot contain cycles.";
    public const string ReportingMemberDoesNotExist = "Reporting member does not exist.";
    public const string InactiveTeamMemberChangeOperational = "An inactive team member cannot change operational status.";
    public const string IdentifierRequired = "An identifier is required.";
}
