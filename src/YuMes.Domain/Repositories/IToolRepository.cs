using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Repositories;

public sealed record AuthorizedTool(Guid Id, string Name, string Description, ToolType Type, string? Endpoint = null, string? RemoteName = null, Guid? ServerId = null, McpAuthenticationType AuthenticationType = McpAuthenticationType.None, Guid? ProjectId = null);

public sealed record McpExecutionConfiguration(string Fields, string Values);

public interface IToolRepository : IGenericRepository<Tool>
{
    Task<IReadOnlyList<AuthorizedTool>> ListAuthorizedForProjectAsync(Guid projectId, Guid agentId, Guid userId, CancellationToken token = default) => throw new NotSupportedException();
    Task<bool> IsAuthorizedForProjectAsync(Guid projectId, AuthorizedTool tool, Guid agentId, Guid userId, CancellationToken token = default) => throw new NotSupportedException();
    Task<McpExecutionConfiguration?> GetMcpExecutionConfigurationAsync(
        Guid projectId, AuthorizedTool tool, CancellationToken token) => throw new NotSupportedException();

    Task<IReadOnlySet<Guid>> GetReferencedIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken token);
    Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token);
    Task<IReadOnlyList<Tool>> ListTrackedByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken token = default);
    Task<IReadOnlyList<Tool>> ListFilteredAsync(ToolType type, Guid? serverId, CancellationToken token);
    Task<Tool?> GetNativeByNameIncludingDeletedAsync(string name, CancellationToken token = default);
}
