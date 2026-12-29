using Microsoft.EntityFrameworkCore;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Infrastructure.Persistence;

namespace YuMes.Infrastructure.Repositories;

internal sealed class ProjectAgentToolRepository(YuMesDbContext context) : IProjectAgentToolRepository
{
    public async Task<IReadOnlyDictionary<Guid, ToolStatus>> ListStatusesAsync(Guid projectAgentId, CancellationToken token) =>
        await context.ProjectAgentTools.AsNoTracking().Where(x => x.ProjectAgentId == projectAgentId)
            .ToDictionaryAsync(x => x.ToolId, x => x.Status, token);

    public async Task<IReadOnlyList<ProjectAgentTool>> ListTrackedForAgentsAsync(
        IReadOnlyCollection<Guid> projectAgentIds, CancellationToken token) =>
        await context.ProjectAgentTools.Where(assignment => projectAgentIds.Contains(assignment.ProjectAgentId))
            .ToListAsync(token);

    public Task<ProjectAgentTool?> GetTrackedAsync(Guid projectAgentId, Guid toolId, CancellationToken token) =>
        context.ProjectAgentTools.SingleOrDefaultAsync(x => x.ProjectAgentId == projectAgentId && x.ToolId == toolId, token);

    public async Task RemoveForToolAsync(Guid toolId, CancellationToken token) =>
        context.ProjectAgentTools.RemoveRange(await context.ProjectAgentTools.Where(x => x.ToolId == toolId).ToListAsync(token));

    public void Add(ProjectAgentTool tool) => context.ProjectAgentTools.Add(tool);

    public void Remove(ProjectAgentTool tool) => context.ProjectAgentTools.Remove(tool);
}
