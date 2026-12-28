using YuMes.Application.ModelConfigurations.Queries;
using YuMes.Application.Tests.Agents;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.ModelConfigurations;

public sealed class GetModelConfigurationProfileTests
{
    [Fact]
    public async Task Returns_workspace_and_project_agents_using_the_model()
    {
        var model = ModelConfiguration.Create(
            ModelProvider.OpenAI, "model-id", "Model name", [], ModelTemperatureSupport.Always, true);
        var workspaceAgent = new ModelConfigurationAgentSummary(Guid.NewGuid(), "Workspace agent", 2, 3);
        var projectAgent = new ModelConfigurationProjectAgentSummary(
            Guid.NewGuid(), Guid.NewGuid(), "Project agent", "Project name", 1, null);
        var models = TestProxy<IModelConfigurationRepository>.Create((method, args) => method.Name switch
        {
            nameof(IModelConfigurationRepository.GetByIdAsync) =>
                Task.FromResult<ModelConfiguration?>(Equals(args![0], model.Id) ? model : null),
            nameof(IModelConfigurationRepository.ListAgentsUsingModelAsync) =>
                Task.FromResult<IReadOnlyList<ModelConfigurationAgentSummary>>([workspaceAgent]),
            nameof(IModelConfigurationRepository.ListProjectAgentsUsingModelAsync) =>
                Task.FromResult<IReadOnlyList<ModelConfigurationProjectAgentSummary>>([projectAgent]),
            _ => throw new NotSupportedException(method.Name)
        });
        var owner = User.CreateOwner("owner", "owner@example.com");
        var users = TestProxy<IUserRepository>.Create((method, args) =>
            method.Name == nameof(IUserRepository.GetByIdAsync)
                ? Task.FromResult<User?>(Equals(args![0], owner.Id) ? owner : null)
                : throw new NotSupportedException(method.Name));
        var handler = new ModelConfigurationQueryHandler(models, users, new TestApplicationContext(owner.Id));

        var profile = await handler.Handle(new GetModelConfigurationProfileQuery(model.Id), default);

        Assert.NotNull(profile);
        Assert.Equal(model.Id, profile.Model.Id);
        Assert.Equal([workspaceAgent], profile.Agents);
        Assert.Equal([projectAgent], profile.ProjectAgents);
    }

    [Fact]
    public async Task Non_owner_cannot_read_model_profile()
    {
        var modelRead = false;
        var models = TestProxy<IModelConfigurationRepository>.Create((method, _) =>
        {
            if (method.Name == nameof(IModelConfigurationRepository.GetByIdAsync))
            {
                modelRead = true;
                return Task.FromResult<ModelConfiguration?>(null);
            }

            throw new NotSupportedException(method.Name);
        });
        var member = User.CreateMember("member", "member@example.com");
        var users = TestProxy<IUserRepository>.Create((method, args) =>
            method.Name == nameof(IUserRepository.GetByIdAsync)
                ? Task.FromResult<User?>(Equals(args![0], member.Id) ? member : null)
                : throw new NotSupportedException(method.Name));
        var handler = new ModelConfigurationQueryHandler(models, users, new TestApplicationContext(member.Id));

        var profile = await handler.Handle(new GetModelConfigurationProfileQuery(Guid.NewGuid()), default);

        Assert.Null(profile);
        Assert.False(modelRead);
    }

    private sealed record TestApplicationContext(Guid? UserId) : IApplicationContext;
}
