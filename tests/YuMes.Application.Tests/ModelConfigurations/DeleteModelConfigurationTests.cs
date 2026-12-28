using YuMes.Application.ModelConfigurations.Commands;
using YuMes.Application.Tests.Agents;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tests.ModelConfigurations;

public sealed class DeleteModelConfigurationTests
{
    [Fact]
    public async Task Deletes_unreferenced_model_after_exact_confirmation()
    {
        var fixture = new Fixture(isReferenced: false);

        var result = await fixture.Handler.Handle(
            new DeleteModelConfigurationCommand(fixture.Model.Id, fixture.Model.ModelId), default);

        Assert.Equal(ModelConfigurationDeleteResult.Deleted, result);
        Assert.True(fixture.ModelRemoved);
        Assert.True(fixture.ReferenceCheckPerformed);
    }

    [Fact]
    public async Task Prevents_deleting_model_referenced_by_agent_versions()
    {
        var fixture = new Fixture(isReferenced: true);

        var result = await fixture.Handler.Handle(
            new DeleteModelConfigurationCommand(fixture.Model.Id, fixture.Model.ModelId), default);

        Assert.Equal(ModelConfigurationDeleteResult.InUse, result);
        Assert.False(fixture.ModelRemoved);
        Assert.True(fixture.ReferenceCheckPerformed);
    }

    [Fact]
    public async Task Requires_exact_model_identifier_before_checking_references()
    {
        var fixture = new Fixture(isReferenced: false);

        var result = await fixture.Handler.Handle(
            new DeleteModelConfigurationCommand(fixture.Model.Id, "different-model"), default);

        Assert.Equal(ModelConfigurationDeleteResult.ConfirmationMismatch, result);
        Assert.False(fixture.ModelRemoved);
        Assert.False(fixture.ReferenceCheckPerformed);
    }

    [Fact]
    public async Task Non_owner_cannot_delete_model_configuration()
    {
        var fixture = new Fixture(isReferenced: false, isOwner: false);

        var result = await fixture.Handler.Handle(
            new DeleteModelConfigurationCommand(fixture.Model.Id, fixture.Model.ModelId), default);

        Assert.Equal(ModelConfigurationDeleteResult.NotFound, result);
        Assert.False(fixture.ModelRemoved);
        Assert.False(fixture.ReferenceCheckPerformed);
    }

    private sealed class Fixture
    {
        public ModelConfiguration Model { get; } = ModelConfiguration.Create(
            ModelProvider.OpenAI, "model-id", "Model name", [], ModelTemperatureSupport.Always, true);

        public bool ModelRemoved { get; private set; }
        public bool ReferenceCheckPerformed { get; private set; }
        public DeleteModelConfigurationHandler Handler { get; }

        public Fixture(bool isReferenced, bool isOwner = true)
        {
            var user = isOwner
                ? User.CreateOwner("owner", "owner@example.com")
                : User.CreateMember("member", "member@example.com");
            var users = TestProxy<IUserRepository>.Create((method, args) =>
                method.Name == nameof(IUserRepository.GetByIdAsync)
                    ? Task.FromResult<User?>(Equals(args![0], user.Id) ? user : null)
                    : throw new NotSupportedException(method.Name));
            var models = TestProxy<IModelConfigurationRepository>.Create((method, args) => method.Name switch
            {
                nameof(IModelConfigurationRepository.GetByIdAsync) =>
                    Task.FromResult<ModelConfiguration?>(Equals(args![0], Model.Id) ? Model : null),
                nameof(IModelConfigurationRepository.IsReferencedAsync) =>
                    ReferenceCheck(isReferenced),
                nameof(IModelConfigurationRepository.Remove) =>
                    RemoveModel(),
                _ => throw new NotSupportedException(method.Name)
            });

            Handler = new DeleteModelConfigurationHandler(
                models, users, new TestApplicationContext(user.Id), new InlineUnitOfWork());
        }

        private Task<bool> ReferenceCheck(bool isReferenced)
        {
            ReferenceCheckPerformed = true;
            return Task.FromResult(isReferenced);
        }

        private object? RemoveModel()
        {
            ModelRemoved = true;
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
