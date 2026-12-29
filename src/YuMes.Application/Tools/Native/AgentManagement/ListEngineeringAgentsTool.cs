using YuMes.Agentic.Tools;
using YuMes.Application.Consts;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Native.AgentManagement;

internal sealed class ListEngineeringAgentsTool(IAgentRepository agentsRepository) : IFunctionProvider
{
    public const string ToolName = "list_engineering_agents";

    public FunctionDefinition GetDefinition() => new(
        Name: ToolName,
        Description: "Lists only enabled YuMes agents in the specified project with their IDs, names, disciplines and status. Does not indicate duty or workload availability.",
        Handler: (Func<CancellationToken, Task<IReadOnlyList<EngineeringTeamMember>>>)RequireProjectScopeAsync);

    internal FunctionDefinition GetDefinition(Guid projectId) => GetDefinition() with
    {
        Handler = (Func<CancellationToken, Task<IReadOnlyList<EngineeringTeamMember>>>)
            (token => ListEngineeringAgentsAsync(projectId, token))
    };

    private static Task<IReadOnlyList<EngineeringTeamMember>> RequireProjectScopeAsync(CancellationToken token) =>
        Task.FromException<IReadOnlyList<EngineeringTeamMember>>(
            new UnauthorizedAccessException(ListEngineeringAgentsToolMessages.AuthorizedProjectScopeRequired));

    private async Task<IReadOnlyList<EngineeringTeamMember>> ListEngineeringAgentsAsync(
        Guid projectId, CancellationToken token)
    {
        if (projectId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(ListEngineeringAgentsToolMessages.AuthorizedProjectScopeRequired);
        }

        return (await agentsRepository.ListForProjectAsync(projectId, token))
            .Where(agent => agent.Status == AgentStatus.Active)
            .Select(agent => new EngineeringTeamMember(
                agent.Id, agent.Name, agent.DisciplineName, null, agent.Status.ToString()))
            .ToArray();
    }
}

internal sealed record EngineeringTeamMember(Guid Id, string Name, string DisciplineName, string? Description, string Status);
