using Mediator;
using YuMes.Agentic.Core;
using YuMes.Application.Agents.Enums;
using YuMes.Application.Agents.Helpers;
using YuMes.Application.Agents.Playground;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Agents.Commands;

public sealed record RunCatalogAgentVersionCommand(
    Guid AgentId,
    Guid VersionId,
    string? Prompt,
    IReadOnlyList<AgentConversationTurn> History,
    Guid? ConversationVersion) : ICommand<PlaygroundResult>;

public sealed class RunCatalogAgentVersionHandler(
    IApplicationContext application,
    IUserRepository users,
    IAgentRepository agents,
    IAgentRunner runtime) : ICommandHandler<RunCatalogAgentVersionCommand, PlaygroundResult>
{
    public async ValueTask<PlaygroundResult> Handle(RunCatalogAgentVersionCommand command, CancellationToken token)
    {
        if (!await CatalogAgentAccess.IsOwnerAsync(application, users, token))
        {
            return new(PlaygroundResultStatus.Unavailable);
        }

        if (string.IsNullOrWhiteSpace(command.Prompt) ||
            command.Prompt.Length > PlaygroundHistoryLimits.MaxPromptLength ||
            command.History.Count > PlaygroundHistoryLimits.MaxTurns ||
            command.History.Any(turn => turn is null ||
                string.IsNullOrWhiteSpace(turn.User) || turn.User.Length > PlaygroundHistoryLimits.MaxUserLength ||
                string.IsNullOrWhiteSpace(turn.Assistant) ||
                turn.Assistant.Length > PlaygroundHistoryLimits.MaxAssistantLength) ||
            command.History.Sum(turn => (long)turn.User.Length + turn.Assistant.Length) >
                PlaygroundHistoryLimits.MaxTotalLength)
        {
            return new(PlaygroundResultStatus.InvalidInput);
        }

        var agent = await agents.GetByIdAsync(command.AgentId, token);
        if (agent is null)
        {
            return new(PlaygroundResultStatus.NotFound);
        }

        var version = agent.Versions.SingleOrDefault(item =>
            item.Id == command.VersionId);
        if (!agent.IsActive || version is null || !version.HasConfiguredModel ||
            string.IsNullOrWhiteSpace(version.Instructions))
        {
            return new(PlaygroundResultStatus.Unavailable);
        }

        if (command.History.Count > 0 && command.ConversationVersion != version.Id)
        {
            return new(PlaygroundResultStatus.VersionChanged);
        }

        // Catalog previews have no project authorization or credentials for executing tools.
        var response = await runtime.RunAsync(new AgentRunRequest
        {
            Agent = new AgentDefinition(
                agent.Name, PlaygroundInstructions.Compose(version.Instructions), version.Model,
                (float?)version.Temperature, ModelReasoningMapping.ToRuntime(version.ReasoningEffort)),
            Input = command.Prompt,
            History = command.History
        }, token);

        if (!await CatalogAgentAccess.IsOwnerAsync(application, users, token))
        {
            return new(PlaygroundResultStatus.Unavailable);
        }

        return new(PlaygroundResultStatus.Completed, response.Output, version.Id);
    }
}
