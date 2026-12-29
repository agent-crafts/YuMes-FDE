namespace YuMes.Domain.Consts;

internal static class AgentMessages
{
    public const string ConfiguredDraftArchivedVersionOn = "Only a configured draft or archived version on a live catalog agent can be activated.";
    public const string DeletedAgentUpdated = "A deleted agent cannot be updated.";
    public const string VersionDoesNotBelongAgent = "The version does not belong to this agent.";
    public const string DisciplineRequired = "A discipline is required.";
    public static string TextLimit(int limit) => $"Use at most {limit} characters and no null characters.";
}
