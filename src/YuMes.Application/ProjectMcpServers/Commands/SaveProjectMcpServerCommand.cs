using Mediator;
using YuMes.Application.ProjectMcpServers.Models;
using YuMes.Application.McpServers.Commands;
using YuMes.Application.Projects.Helpers;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;
using System.Text.Json;

namespace YuMes.Application.ProjectMcpServers.Commands;

public sealed record SaveProjectMcpServerCommand(Guid ProjectId, Guid ServerId, bool Enabled, string? ConfigurationValues, bool IsValid, bool PreserveAvailability = false) : ICommand<ProjectMcpOperationResult>;

public sealed class SaveProjectMcpServerHandler(ProjectManagementAccess access, IProjectMcpServerRepository integrations, IMcpServerRepository servers, IUnitOfWork work)
    : ICommandHandler<SaveProjectMcpServerCommand, ProjectMcpOperationResult>
{
    public async ValueTask<ProjectMcpOperationResult> Handle(SaveProjectMcpServerCommand command, CancellationToken token)
    {
        if (await access.GetAsync(command.ProjectId, token) is null)
            return ProjectMcpOperationResult.Missing();
        var integration = await integrations.GetAsync(command.ProjectId, command.ServerId, token);
        if (integration is null) return ProjectMcpOperationResult.Missing();
        var invalid = new ProjectMcpOperationResult(false, "Enter a JSON object with unique names and string values within the size limit.");
        if (!command.IsValid) return invalid;
        var server = await servers.GetByIdAsync(command.ServerId, token);
        if (server is null) return ProjectMcpOperationResult.Missing();
        if (!McpConfigurationFields.TryParseDefinitions(server.ConfigurationFields, out var fields))
            return invalid;
        try
        {
            using var document = JsonDocument.Parse(command.ConfigurationValues ?? "{}");
            if (document.RootElement.ValueKind != JsonValueKind.Object ||
                document.RootElement.EnumerateObject().Any(value => !fields.ContainsKey(value.Name) ||
                    value.Value.ValueKind != JsonValueKind.String || value.Value.GetString()!.Length > 500) ||
                document.RootElement.EnumerateObject().Select(value => value.Name).Distinct(StringComparer.Ordinal).Count() !=
                    document.RootElement.EnumerateObject().Count())
                return invalid;
        }
        catch (JsonException)
        {
            return invalid;
        }

        if (!command.PreserveAvailability && command.Enabled)
        {
            var requirement = ProjectMcpActivationRequirements.Evaluate(
                server, integration with { ConfigurationValues = command.ConfigurationValues ?? "" });
            if (requirement != IntegrationManagementResult.Saved)
            {
                return new ProjectMcpOperationResult(false, "Complete project configuration and credentials before enabling.");
            }
        }

        var saved = new ProjectMcpOperationResult(true, "Integration configuration saved.");
        try
        {
            return await work.ExecuteAsync(async ct =>
                await integrations.SetAsync(command.ProjectId, command.ServerId,
                    command.PreserveAvailability ? integration.IsEnabled : command.Enabled, command.ConfigurationValues ?? "", ct)
                    ? saved : new ProjectMcpOperationResult(false, "This integration is unavailable."),
                saved, _ => new ProjectMcpOperationResult(false, "The configuration changed. Reload and try again."), token);
        }
        catch (ArgumentException) { return invalid; }
    }
}
