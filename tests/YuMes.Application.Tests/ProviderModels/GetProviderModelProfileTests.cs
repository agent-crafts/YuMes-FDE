using YuMes.Application.ProviderModels.Queries;
using YuMes.Application.Tests.Agents;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.ProviderModels;

public sealed class GetProviderModelProfileTests
{
    [Fact]
    public async Task Returns_workspace_and_project_agents_using_the_model()
    {
        var model = ProviderModel.Create(
            ModelProvider.OpenAI, "model-id", "Model name", [], ModelTemperatureSupport.Always, true);
        var workspaceAgent = new ProviderModelAgentSummary(Guid.NewGuid(), "Workspace agent", 2, 3);
        var projectAgent = new ProviderModelProjectAgentSummary(
            Guid.NewGuid(), Guid.NewGuid(), "Project agent", "Project name", 1, null);
        var models = TestProxy<IProviderModelRepository>.Create((method, args) => method.Name switch
        {
            nameof(IProviderModelRepository.GetByIdAsync) =>
                Task.FromResult<ProviderModel?>(Equals(args![0], model.Id) ? model : null),
            nameof(IProviderModelRepository.IsReferencedAsync) => Task.FromResult(true),
            nameof(IProviderModelRepository.ListAgentsUsingModelAsync) =>
                Task.FromResult<IReadOnlyList<ProviderModelAgentSummary>>([workspaceAgent]),
            nameof(IProviderModelRepository.ListProjectAgentsUsingModelAsync) =>
                Task.FromResult<IReadOnlyList<ProviderModelProjectAgentSummary>>([projectAgent]),
            _ => throw new NotSupportedException(method.Name)
        });
        var owner = User.CreateOwner("owner", "owner@example.com");
        var users = TestProxy<IUserRepository>.Create((method, args) =>
            method.Name == nameof(IUserRepository.GetByIdAsync)
                ? Task.FromResult<User?>(Equals(args![0], owner.Id) ? owner : null)
                : throw new NotSupportedException(method.Name));
        var handler = new GetProviderModelProfileHandler(models, users, new TestApplicationContext(owner.Id));

        var profile = await handler.Handle(new GetProviderModelProfileQuery(model.Id), default);

        Assert.NotNull(profile);
        Assert.Equal(model.Id, profile.Model.Id);
        Assert.True(profile.IsReferenced);
        Assert.Equal([workspaceAgent], profile.Agents);
        Assert.Equal([projectAgent], profile.ProjectAgents);
    }

    [Fact]
    public async Task Non_owner_cannot_read_model_profile()
    {
        var modelRead = false;
        var models = TestProxy<IProviderModelRepository>.Create((method, _) =>
        {
            if (method.Name == nameof(IProviderModelRepository.GetByIdAsync))
            {
                modelRead = true;
                return Task.FromResult<ProviderModel?>(null);
            }

            throw new NotSupportedException(method.Name);
        });
        var member = User.CreateMember("member", "member@example.com");
        var users = TestProxy<IUserRepository>.Create((method, args) =>
            method.Name == nameof(IUserRepository.GetByIdAsync)
                ? Task.FromResult<User?>(Equals(args![0], member.Id) ? member : null)
                : throw new NotSupportedException(method.Name));
        var handler = new GetProviderModelProfileHandler(models, users, new TestApplicationContext(member.Id));

        var profile = await handler.Handle(new GetProviderModelProfileQuery(Guid.NewGuid()), default);

        Assert.Null(profile);
        Assert.False(modelRead);
    }

    private sealed record TestApplicationContext(Guid? UserId) : IApplicationContext;
}
