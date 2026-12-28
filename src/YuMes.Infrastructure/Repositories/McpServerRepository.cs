using Microsoft.EntityFrameworkCore;
using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;
using YuMes.Infrastructure.Persistence;

namespace YuMes.Infrastructure.Repositories;

internal sealed class McpServerRepository(YuMesDbContext context) : GenericRepository<McpServer>(context), IMcpServerRepository
{
    public async Task<IReadOnlyList<YuMes.Domain.Repositories.IntegrationCatalogCounts>> GetCatalogCountsAsync(
        IReadOnlyCollection<Guid> serverIds, CancellationToken token)
    {
        return await context.McpServers.AsNoTracking()
            .Where(server => serverIds.Contains(server.Id))
            .Select(server => new IntegrationCatalogCounts(
                server.Id,
                context.Agents.Count(agent => agent.IsActive && context.Tools.Any(tool =>
                    tool.IsActive && tool.Type == YuMes.Domain.Enums.ToolType.Mcp &&
                    tool.Permissions.Any(permission => permission.AgentId == agent.Id) &&
                    context.McpTools.Any(remote => remote.ToolId == tool.Id && remote.McpServerId == server.Id))),
                context.McpTools.Count(remote => remote.McpServerId == server.Id &&
                    context.Tools.Any(tool => tool.Id == remote.ToolId && tool.IsActive &&
                        tool.Type == YuMes.Domain.Enums.ToolType.Mcp))))
            .ToListAsync(token);
    }

    public Task<McpServerConnectionSettings?> GetConnectionSettingsAsync(Guid id, CancellationToken token) =>
        context.Set<McpServer>()
            .Where(server => server.Id == id && server.IsActive)
            .Select(server => new McpServerConnectionSettings(server.Endpoint, server.AuthenticationType))
            .SingleOrDefaultAsync(token);

    public Task<string?> GetEndpointAsync(Guid id, CancellationToken token) =>
        context.Set<McpServer>()
            .Where(server => server.Id == id)
            .Select(server => server.Endpoint)
            .SingleOrDefaultAsync(token);

    public async Task<IReadOnlyList<McpServer>> ListByStatusAsync(bool? enabled, CancellationToken token)
    {
        var query = context.Set<McpServer>().AsNoTracking();
        if (enabled.HasValue) query = query.Where(server => server.IsActive == enabled.Value);
        return await query.OrderBy(server => server.Id).Take(100).ToListAsync(token);
    }
}
