using Mediator;
using YuMes.Application.Projects.Helpers;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Agents.Queries;

public sealed record GetAgentListingQuery(bool CatalogOnly = false) : IQuery<AgentListingResult>;

public sealed record AgentListingResult(
    Project? Project,
    IReadOnlyList<AgentSummary>? CatalogAgents,
    IReadOnlyList<ProjectAgentSummary>? ProjectAgents,
    IReadOnlyDictionary<Guid, AgentStatus>? CatalogProjectStatuses = null,
    string? StatusProjectName = null,
    Guid? StatusProjectId = null);

public sealed class GetAgentListingHandler(
    IApplicationContext context,
    IUserRepository users,
    ProjectManagementAccess access,
    IAgentRepository agents,
    IProjectAgentRepository projectAgents)
    : IQueryHandler<GetAgentListingQuery, AgentListingResult>
{
    public async ValueTask<AgentListingResult> Handle(GetAgentListingQuery query, CancellationToken token)
    {
        if (context.UserId is not Guid userId ||
            await users.GetByIdAsync(userId, token) is not { IsActive: true } user)
        {
            return new AgentListingResult(null, null, null);
        }

        if (query.CatalogOnly)
        {
            if (user.Role != UserRole.Owner)
            {
                return new AgentListingResult(null, null, null);
            }

            var selected = context.ProjectId is Guid selectedId
                ? await access.GetAsync(selectedId, user, token)
                : null;
            var statuses = selected is null
                ? null
                : await projectAgents.ListStatusesAsync(selected.Id, token);
            return new AgentListingResult(null, await agents.ListAsync(token), null, statuses, selected?.Name, selected?.Id);
        }

        var project = context.ProjectId is Guid projectId
            ? await access.GetAsync(projectId, user, token)
            : null;

        if (project is not null)
        {
            return new AgentListingResult(
                project,
                await agents.ListAsync(token),
                await agents.ListForProjectAsync(project.Id, token));
        }

        if (user.Role != UserRole.Owner)
        {
            return new AgentListingResult(null, null, null);
        }

        return new AgentListingResult(null, await agents.ListAsync(token), null);
    }
}
