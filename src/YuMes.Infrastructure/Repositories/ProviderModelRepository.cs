using Microsoft.EntityFrameworkCore;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Infrastructure.Persistence;

namespace YuMes.Infrastructure.Repositories;

internal sealed class ProviderModelRepository(YuMesDbContext context)
    : GenericRepository<ProviderModel>(context), IProviderModelRepository
{
    public async Task<IReadOnlyList<ProviderModel>> ListModelsAsync(bool enabledOnly, CancellationToken token) =>
        await context.ProviderModels.AsNoTracking()
            .Where(model => !enabledOnly || model.IsEnabled)
            .OrderBy(model => model.DisplayName).ThenBy(model => model.ModelId)
            .ToListAsync(token);

    public Task<ProviderModel?> FindAsync(ModelProvider provider, string modelId, CancellationToken token) =>
        context.ProviderModels.AsNoTracking()
            .SingleOrDefaultAsync(model => model.Provider == provider && model.ModelId == modelId, token);

    public async Task<IReadOnlyDictionary<string, int>> CountAgentsUsingModelsAsync(CancellationToken token)
    {
        var catalogCounts = await context.Agents.AsNoTracking()
            .SelectMany(agent => agent.Versions
                .Where(version => version.Status == AgentVersionStatus.Active)
                .Select(version => new { version.Model, AgentId = agent.Id }))
            .Distinct()
            .GroupBy(item => item.Model)
            .Select(group => new { ModelId = group.Key, Count = group.Count() })
            .ToListAsync(token);

        var projectCounts = await (
            from assignment in context.ProjectAgents.AsNoTracking()
            join agent in context.Agents.AsNoTracking() on assignment.AgentId equals agent.Id
            join project in context.Projects.AsNoTracking() on assignment.ProjectId equals project.Id
            from version in assignment.Versions
            where version.Status == AgentVersionStatus.Active
            select new { version.Model, AssignmentId = assignment.Id })
            .Distinct()
            .GroupBy(item => item.Model)
            .Select(group => new { ModelId = group.Key, Count = group.Count() })
            .ToListAsync(token);

        return catalogCounts.Concat(projectCounts)
            .GroupBy(item => item.ModelId)
            .ToDictionary(group => group.Key, group => group.Sum(item => item.Count));
    }

    public async Task<bool> IsReferencedAsync(string modelId, CancellationToken token) =>
        await context.AgentVersions.IgnoreQueryFilters()
            .AnyAsync(version => version.Model == modelId, token) ||
        await context.ProjectAgentVersions.IgnoreQueryFilters()
            .AnyAsync(version => version.Model == modelId, token);

    public async Task<IReadOnlyList<ProviderModelAgentSummary>> ListAgentsUsingModelAsync(
        string modelId, CancellationToken token) =>
        await context.Agents.IgnoreQueryFilters().AsNoTracking()
            .Where(agent => agent.Versions.Any(version =>
                version.Model == modelId))
            .OrderBy(agent => agent.Name)
            .ThenBy(agent => agent.Id)
            .Select(agent => new ProviderModelAgentSummary(
                agent.Id,
                agent.Name,
                agent.Versions.Count(version => version.Model == modelId),
                agent.Versions
                    .Where(version => version.Model == modelId && version.Status == AgentVersionStatus.Active)
                    .Select(version => (int?)version.VersionNumber)
                    .FirstOrDefault())
            {
                DisciplineName = context.Disciplines.Where(d => d.Id == agent.DisciplineId).Select(d => d.Name).FirstOrDefault()
            })
            .ToListAsync(token);

    public async Task<IReadOnlyList<ProviderModelProjectAgentSummary>> ListProjectAgentsUsingModelAsync(
        string modelId, CancellationToken token) =>
        await (from assignment in context.ProjectAgents.IgnoreQueryFilters().AsNoTracking()
               join agent in context.Agents.IgnoreQueryFilters().AsNoTracking() on assignment.AgentId equals agent.Id
               join project in context.Projects.IgnoreQueryFilters().AsNoTracking() on assignment.ProjectId equals project.Id
               where assignment.Versions.Any(version =>
                   version.Model == modelId && version.Status == AgentVersionStatus.Active)
               orderby project.Name, agent.Name, assignment.Id
               select new ProviderModelProjectAgentSummary(
                   agent.Id,
                   project.Id,
                   agent.Name,
                   project.Name,
                   assignment.Versions.Count(version => version.Model == modelId),
                   assignment.Versions
                       .Where(version => version.Model == modelId && version.Status == AgentVersionStatus.Active)
                       .Select(version => (int?)version.VersionNumber)
                       .FirstOrDefault())
               {
                   DisciplineName = context.Disciplines.Where(d => d.Id == agent.DisciplineId).Select(d => d.Name).FirstOrDefault()
               })
            .ToListAsync(token);
}
