using Mediator;
using YuMes.Application.Projects.Helpers;
using YuMes.Application.McpServers.Queries;
using YuMes.Domain.Repositories;

namespace YuMes.Application.ProjectMcpServers.Queries;

public sealed record ProjectIntegrationPage(
    Guid ProjectId, string ProjectName, ProjectMcpServerItem Integration, IReadOnlyList<string> Tools,
    IReadOnlyList<IntegrationAssignedAgent> Agents);

public sealed record GetProjectIntegrationPageQuery(Guid ProjectId, Guid ServerId) : IQuery<ProjectIntegrationPage?>;

public sealed class GetProjectIntegrationPageHandler(
    ProjectManagementAccess access, IProjectMcpServerRepository integrations, ISender sender)
    : IQueryHandler<GetProjectIntegrationPageQuery, ProjectIntegrationPage?>
{
    public async ValueTask<ProjectIntegrationPage?> Handle(GetProjectIntegrationPageQuery query, CancellationToken token)
    {
        var project = await access.GetAsync(query.ProjectId, token);
        if (project is null) return null;

        var integration = await integrations.GetAsync(project.Id, query.ServerId, token);
        if (integration is null) return null;

        var profile = await sender.Send(new GetIntegrationProfileQuery(query.ServerId, project.Id, false), token);
        if (profile is null) return null;

        var activeToolIds = (profile.ToolDetails ?? []).Where(tool => tool.IsActive).Select(tool => tool.Id).ToHashSet();
        return new(project.Id, project.Name, integration,
            (profile.RemoteTools ?? []).Where(tool => activeToolIds.Contains(tool.ToolId))
                .Select(tool => tool.RemoteName).ToArray(),
            profile.AssignedAgents ?? []);
    }
}
