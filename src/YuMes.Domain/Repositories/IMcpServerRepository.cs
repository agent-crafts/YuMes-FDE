using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Repositories;

public sealed record McpServerConnectionSettings(string Endpoint, McpAuthenticationType AuthenticationType);

public interface IMcpServerRepository : IGenericRepository<McpServer>
{
    Task<McpServerConnectionSettings?> GetConnectionSettingsAsync(Guid id, CancellationToken token);
    Task<string?> GetEndpointAsync(Guid id, CancellationToken token);
    Task<IReadOnlyList<McpServer>> ListByStatusAsync(bool? enabled, CancellationToken token);
}
