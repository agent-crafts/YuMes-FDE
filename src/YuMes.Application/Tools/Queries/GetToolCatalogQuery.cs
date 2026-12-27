using Mediator;
using YuMes.Application.Projects.Queries;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Application.Tools.Queries;

public sealed record GetToolCatalogQuery(ToolType Type, Guid? ServerId, Guid? ProjectId, bool IsOwner)
    : IQuery<ToolCatalogPage?>;
public sealed record ToolCatalogPage(Project? Project, ToolCatalogResult Catalog);

public sealed class GetToolCatalogPageHandler(ISender sender)
    : IQueryHandler<GetToolCatalogQuery, ToolCatalogPage?>
{
    public async ValueTask<ToolCatalogPage?> Handle(GetToolCatalogQuery query, CancellationToken token)
    {
        var project = query.IsOwner && !query.ProjectId.HasValue
            ? null
            : await sender.Send(new GetManageableProjectQuery(query.ProjectId), token);
        if (project is null && (query.ProjectId.HasValue || !query.IsOwner)) return null;
        var catalog = await sender.Send(new ListToolsQuery(query.Type, query.ServerId, project?.Id, query.IsOwner), token);
        return new(project, catalog);
    }
}
