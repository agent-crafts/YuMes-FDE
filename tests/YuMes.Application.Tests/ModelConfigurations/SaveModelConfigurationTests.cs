using YuMes.Application.ModelConfigurations.Commands;
using YuMes.Application.Tests.Agents;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.ModelConfigurations;

public sealed class SaveModelConfigurationTests
{
    [Fact]
    public async Task New_models_are_enabled()
    {
        var fixture = new Fixture(existing: null);

        var result = await fixture.Handler.Handle(new(
            null, ModelProvider.OpenAI, "model", "Model", [], ModelTemperatureSupport.Always), default);

        Assert.Equal(ModelConfigurationSaveResult.Saved, result);
        Assert.NotNull(fixture.Added);
        Assert.True(fixture.Added.IsEnabled);
    }

    [Fact]
    public async Task Editing_preserves_availability()
    {
        var model = ModelConfiguration.Create(
            ModelProvider.OpenAI, "model", "Model", [], ModelTemperatureSupport.Always, false);
        var fixture = new Fixture(model);

        var result = await fixture.Handler.Handle(new(
            model.Id, ModelProvider.OpenAI, "model", "Updated", [], ModelTemperatureSupport.Always), default);

        Assert.Equal(ModelConfigurationSaveResult.Saved, result);
        Assert.Equal("Updated", model.DisplayName);
        Assert.False(model.IsEnabled);
    }

    private sealed class Fixture
    {
        public ModelConfiguration? Added { get; private set; }
        public SaveModelConfigurationHandler Handler { get; }

        public Fixture(ModelConfiguration? existing)
        {
            var owner = User.CreateOwner("owner", "owner@example.com");
            var users = TestProxy<IUserRepository>.Create((method, _) =>
                method.Name == nameof(IUserRepository.GetByIdAsync)
                    ? Task.FromResult<User?>(owner)
                    : throw new NotSupportedException(method.Name));
            var models = TestProxy<IModelConfigurationRepository>.Create((method, args) => method.Name switch
            {
                nameof(IModelConfigurationRepository.FindAsync) => Task.FromResult(existing),
                nameof(IModelConfigurationRepository.GetByIdAsync) => Task.FromResult(existing),
                nameof(IModelConfigurationRepository.Add) => Capture((ModelConfiguration)args![0]!),
                _ => throw new NotSupportedException(method.Name)
            });

            Handler = new SaveModelConfigurationHandler(
                models, users, new TestApplicationContext(owner.Id), new InlineUnitOfWork());
        }

        private object? Capture(ModelConfiguration model)
        {
            Added = model;
            return null;
        }
    }

    private sealed record TestApplicationContext(Guid? UserId) : IApplicationContext;

    private sealed class InlineUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken token = default) => Task.FromResult(1);

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            Func<TResult, bool> succeeded,
            Func<PersistenceFailure, TResult> onFailure,
            CancellationToken token = default) =>
            await operation(token);
    }
}
