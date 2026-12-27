using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Repositories;

public interface IProjectAgentRepository
{
    Task<IReadOnlyDictionary<Guid, AgentStatus>> ListStatusesAsync(Guid projectId, CancellationToken token);
    Task<IReadOnlyList<ProjectAgent>> ListTrackedForAgentsAsync(Guid projectId, IReadOnlyCollection<Guid> agentIds, CancellationToken token);
    Task<ProjectAgent?> GetTrackedAsync(Guid projectId, Guid agentId, CancellationToken token);
    Task<bool> IsEnabledForUserAsync(Guid projectId, Guid agentId, Guid userId, CancellationToken token);
    Task<bool> ArchiveActiveVersionAsync(ProjectAgentVersion? previous, CancellationToken token) =>
        throw new NotSupportedException();
    void Add(ProjectAgent agent);
}
