using Mediator;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Agents.Queries;

public sealed record GetAgentQuery(Guid AgentId) : IQuery<AgentDetails?>;

public sealed record AgentDetails(
    Guid Id,
    string Name,
    string? Description,
    AgentStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    IReadOnlyList<AgentVersionDetails> Versions,
    Guid? ProjectId = null,
    string? ProjectName = null,
    Guid DisciplineId = default,
    string? DisciplineName = null,
    AgentVersionSummaryDetails? ActiveVersion = null)
{
    internal static AgentDetails From(Agent agent, string? disciplineName)
    {
        var versions = agent.Versions
            .OrderByDescending(v => v.VersionNumber)
            .Select(v => new AgentVersionDetails(
                v.Id,
                v.VersionNumber,
                v.Status,
                v.Instructions,
                v.Model,
                v.Temperature,
                v.HasConfiguredModel,
                agent.CanActivate(v),
                v.ActivatedAtUtc,
                v.ReasoningEffort))
            .ToList()
            .AsReadOnly();

        var version = versions.SingleOrDefault(item => item.Status == AgentVersionStatus.Active);
        var active = version is null
            ? null
            : new AgentVersionSummaryDetails(
                version.VersionNumber,
                version.Instructions,
                version.Model,
                version.Temperature,
                version.ActivatedAtUtc,
                version.ReasoningEffort);

        return new(agent.Id, agent.Name, agent.Description, AgentStatus.Disabled, agent.CreatedAtUtc, agent.UpdatedAtUtc,
            versions, DisciplineId: agent.DisciplineId, DisciplineName: disciplineName, ActiveVersion: active);
    }
}

public sealed record AgentVersionSummaryDetails(
    int VersionNumber,
    string Instructions,
    string Model,
    decimal? Temperature,
    DateTimeOffset? ActivatedAtUtc,
    ModelReasoningEffort? ReasoningEffort = null);

public sealed record AgentVersionDetails(
    Guid Id,
    int VersionNumber,
    AgentVersionStatus Status,
    string Instructions,
    string Model,
    decimal? Temperature,
    bool HasConfiguredModel,
    bool CanActivate,
    DateTimeOffset? ActivatedAtUtc,
    ModelReasoningEffort? ReasoningEffort = null);

public sealed class GetAgentHandler(
    IAgentRepository agents,
    IDisciplineRepository disciplines) : IQueryHandler<GetAgentQuery, AgentDetails?>
{
    public async ValueTask<AgentDetails?> Handle(GetAgentQuery query, CancellationToken token)
    {
        var agent = await agents.GetByIdAsync(query.AgentId, token);

        if (agent is null)
        {
            return null;
        }

        var discipline = await disciplines.GetByIdAsync(agent.DisciplineId, token);
        return AgentDetails.From(agent, discipline?.Name);
    }
}
