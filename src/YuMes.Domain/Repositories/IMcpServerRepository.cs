using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Repositories;

public sealed record McpServerConnectionSettings(string Endpoint, McpAuthenticationType AuthenticationType);

public sealed record IntegrationCatalogCounts(Guid ServerId, int AgentCount, int ToolCount);

public interface IMcpServerRepository : IGenericRepository<McpServer>
{
    Task<IReadOnlyList<IntegrationCatalogCounts>> GetCatalogCountsAsync(IReadOnlyCollection<Guid> serverIds, CancellationToken token);
    Task<McpServerConnectionSettings?> GetConnectionSettingsAsync(Guid id, CancellationToken token);
    Task<string?> GetEndpointAsync(Guid id, CancellationToken token);
    Task<IReadOnlyList<McpServer>> ListByStatusAsync(bool? enabled, CancellationToken token);
}
