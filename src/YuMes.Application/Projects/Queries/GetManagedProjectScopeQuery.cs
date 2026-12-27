using Mediator;
using YuMes.Application.Projects.Helpers;
using YuMes.Domain.Entities;
using YuMes.Domain.Services;

namespace YuMes.Application.Projects.Queries;

public sealed record GetManagedProjectScopeQuery(Guid? ProjectId) : IQuery<Project?>;

public sealed class GetManagedProjectScopeHandler(ProjectManagementAccess access, IApplicationContext application)
    : IQueryHandler<GetManagedProjectScopeQuery, Project?>
{
    public async ValueTask<Project?> Handle(GetManagedProjectScopeQuery query, CancellationToken token) =>
        (query.ProjectId ?? application.ProjectId) is Guid id
            ? await access.GetAsync(id, token) : null;
}
