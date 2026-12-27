using Mediator;
using YuMes.Application.Agents.Enums;
using YuMes.Application.ProjectAgents.Queries;
using YuMes.Domain.Enums;

namespace YuMes.Application.Agents.Queries;

public sealed record GetAgentPlaygroundQuery(Guid AgentId, Guid ProjectId, Guid? VersionId = null)
    : IQuery<AgentPlaygroundSelection>;

public sealed record AgentPlaygroundSelection(AgentSelectionStatus Status, AgentDetails? Agent = null);

public sealed class GetAgentPlaygroundHandler(ISender sender)
    : IQueryHandler<GetAgentPlaygroundQuery, AgentPlaygroundSelection>
{
    public async ValueTask<AgentPlaygroundSelection> Handle(
        GetAgentPlaygroundQuery query,
        CancellationToken token)
    {
        if (query.ProjectId == Guid.Empty ||
            await sender.Send(new GetProjectAgentVersionsQuery(query.ProjectId, query.AgentId), token) is not { } agent)
        {
            return new(AgentSelectionStatus.NotFound);
        }

        if (query.VersionId is Guid versionId)
        {
            var version = agent.Versions.SingleOrDefault(item => item.Id == versionId);
            if (version is null)
            {
                return new(AgentSelectionStatus.NotFound);
            }

            if (version.Status != AgentVersionStatus.Draft)
            {
                return new(AgentSelectionStatus.InvalidTransition);
            }
        }

        return new(AgentSelectionStatus.Found, agent);
    }
}
