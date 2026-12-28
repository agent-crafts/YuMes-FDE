using Microsoft.EntityFrameworkCore;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Infrastructure.Persistence;

namespace YuMes.Infrastructure.Repositories;

internal sealed class ModelConfigurationRepository(YuMesDbContext context)
    : GenericRepository<ModelConfiguration>(context), IModelConfigurationRepository
{
    public async Task<IReadOnlyList<ModelConfiguration>> ListModelsAsync(bool enabledOnly, CancellationToken token) =>
        await context.ModelConfigurations.AsNoTracking()
            .Where(model => !enabledOnly || model.IsEnabled)
            .OrderBy(model => model.DisplayName).ThenBy(model => model.ModelId)
            .ToListAsync(token);

    public Task<ModelConfiguration?> FindAsync(ModelProvider provider, string modelId, CancellationToken token) =>
        context.ModelConfigurations.AsNoTracking()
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

    public async Task<IReadOnlyList<ModelConfigurationAgentSummary>> ListAgentsUsingModelAsync(
        string modelId, CancellationToken token) =>
        await context.Agents.AsNoTracking()
            .Where(agent => agent.Versions.Any(version =>
                version.Model == modelId && version.Status == AgentVersionStatus.Active))
            .OrderBy(agent => agent.Name)
            .ThenBy(agent => agent.Id)
            .Select(agent => new ModelConfigurationAgentSummary(
                agent.Id,
                agent.Name,
                agent.Versions.Count(version => version.Model == modelId),
                agent.Versions
                    .Where(version => version.Model == modelId && version.Status == AgentVersionStatus.Active)
                    .Select(version => (int?)version.VersionNumber)
                    .FirstOrDefault()))
            .ToListAsync(token);

    public async Task<IReadOnlyList<ModelConfigurationProjectAgentSummary>> ListProjectAgentsUsingModelAsync(
        string modelId, CancellationToken token) =>
        await (from assignment in context.ProjectAgents.AsNoTracking()
               join agent in context.Agents.AsNoTracking() on assignment.AgentId equals agent.Id
               join project in context.Projects.AsNoTracking() on assignment.ProjectId equals project.Id
               where assignment.Versions.Any(version =>
                   version.Model == modelId && version.Status == AgentVersionStatus.Active)
               orderby project.Name, agent.Name, assignment.Id
               select new ModelConfigurationProjectAgentSummary(
                   agent.Id,
                   project.Id,
                   agent.Name,
                   project.Name,
                   assignment.Versions.Count(version => version.Model == modelId),
                   assignment.Versions
                       .Where(version => version.Model == modelId && version.Status == AgentVersionStatus.Active)
                       .Select(version => (int?)version.VersionNumber)
                       .FirstOrDefault()))
            .ToListAsync(token);
}
