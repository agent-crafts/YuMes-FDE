using Mediator;
using YuMes.Application.Projects.Helpers;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Repositories;

namespace YuMes.Application.ProjectMcpServers.Queries;

public sealed record ProjectIntegrationPage(
    Guid ProjectId, string ProjectName, ProjectMcpServerItem Integration, IReadOnlyList<string> Tools);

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

        var tools = await sender.Send(new ListMcpServerToolsQuery(query.ServerId), token);
        return new(project.Id, project.Name, integration,
            tools.Where(tool => tool.Detail.IsActive).Select(tool => tool.RemoteTool.RemoteName).ToArray());
    }
}
