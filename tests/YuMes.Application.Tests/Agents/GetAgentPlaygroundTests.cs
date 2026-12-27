using YuMes.Application.Agents.Enums;
using YuMes.Application.Agents.Queries;
using YuMes.Application.ProjectAgents.Queries;

namespace YuMes.Application.Tests.Agents;

public sealed class GetAgentPlaygroundTests
{
    [Fact]
    public async Task Missing_explicit_project_does_not_resolve_agent()
    {
        var sender = TestProxy<Mediator.ISender>.Create((method, args) =>
            throw new InvalidOperationException("Missing scope must not resolve an agent."));
        var result = await new GetAgentPlaygroundHandler(sender).Handle(new(Guid.NewGuid(), Guid.Empty), default);
        Assert.Equal(AgentSelectionStatus.NotFound, result.Status);
        Assert.Null(result.Agent);
    }

    [Fact]
    public async Task Only_the_explicit_project_is_used_to_resolve_playground()
    {
        var projectId = Guid.NewGuid();
        var agentId = Guid.NewGuid();
        var sender = TestProxy<Mediator.ISender>.Create((method, args) =>
        {
            var query = Assert.IsType<GetProjectAgentVersionsQuery>(args![0]);
            Assert.Equal(projectId, query.ProjectId);
            Assert.Equal(agentId, query.AgentId);
            return new ValueTask<AgentDetails?>((AgentDetails?)null);
        });
        var result = await new GetAgentPlaygroundHandler(sender).Handle(new(agentId, projectId), default);
        Assert.Equal(AgentSelectionStatus.NotFound, result.Status);
        Assert.Null(result.Agent);
    }
}
