using System.Text.Json;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Application.ProjectMcpServers.Commands;
using YuMes.Application.ProjectMcpServers.Queries;
using YuMes.Application.ProjectMcpServers.Models;
using YuMes.Web.Authentication;

namespace YuMes.Web.Controllers;

[Authorize(Policy = YuMesAuthentication.ProjectManagementPolicy)]
[Route("projects/{projectId:guid}/integrations")]
[AutoValidateAntiforgeryToken]
public sealed class ProjectMcpServersController(ISender sender) : Controller
{

    [HttpGet]
    public async Task<IActionResult> Index(Guid projectId, CancellationToken token)
    {
        var result = await sender.Send(new ListProjectMcpServersQuery(projectId), token);
        return result is null ? NotFound() : View(new ProjectMcpServerListModel(result.ProjectId, result.ProjectName, result.Items));
    }

    [HttpGet("{serverId:guid}")]
    public async Task<IActionResult> Profile(Guid projectId, Guid serverId, CancellationToken token)
    {
        var result = await sender.Send(new GetProjectIntegrationPageQuery(projectId, serverId), token);
        return result is null ? NotFound() : View(result);
    }

    [HttpPost("{serverId:guid}/status")]
    public async Task<IActionResult> Status(
        Guid projectId, Guid serverId, bool enabled, string confirmationName, CancellationToken token)
    {
        var result = await sender.Send(new SetProjectMcpServerStatusCommand(
            projectId, serverId, enabled, confirmationName, ModelState.IsValid), token);
        if (result == YuMes.Application.McpServers.Commands.IntegrationManagementResult.NotFound) return NotFound();
        var success = result == YuMes.Application.McpServers.Commands.IntegrationManagementResult.Saved;
        return ConfigurationResponse(projectId, serverId, new ProjectMcpOperationResult(success,
            success ? "Integration availability updated." : "Check the integration credentials and try again."), "overview");
    }

    [HttpPost("{serverId:guid}")]
    public async Task<IActionResult> Save(Guid projectId, Guid serverId, bool enabled, string? configurationValues, CancellationToken token)
    {
        var result = await sender.Send(new SaveProjectMcpServerCommand(projectId, serverId, enabled, configurationValues, ModelState.IsValid), token);
        return ConfigurationResponse(projectId, serverId, result);
    }

    [HttpPost("{serverId:guid}/fields")]
    public async Task<IActionResult> SaveFields(
        Guid projectId, Guid serverId, Dictionary<string, string> values, CancellationToken token)
    {
        var result = await sender.Send(new SaveProjectMcpServerCommand(
            projectId, serverId, false, JsonSerializer.Serialize(values.Where(pair => !string.IsNullOrWhiteSpace(pair.Value))
                .ToDictionary(pair => pair.Key, pair => pair.Value)), ModelState.IsValid,
            PreserveAvailability: true), token);
        return ConfigurationResponse(projectId, serverId, result);
    }

    [HttpPost("{serverId:guid}/test")]
    public async Task<IActionResult> Test(Guid projectId, Guid serverId, CancellationToken token)
    {
        var result = await sender.Send(new TestProjectMcpConnectionCommand(projectId, serverId), token);
        if (result.NotFound) return NotFound();
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest") return Ok(new { success = result.Success, message = result.Message });
        return ConfigurationResponse(projectId, serverId, result, "connection-test");
    }

    [HttpPost("{serverId:guid}/credential")]
    public async Task<IActionResult> Credential(Guid projectId, Guid serverId, string? bearerToken,
        string? username, string? password, string? apiKeyHeader, string? apiKey,
        DateOnly? expirationDate, bool remove, CancellationToken token)
    {
        var result = await sender.Send(new UpdateProjectMcpCredentialCommand(projectId, serverId,
            bearerToken, username, password, apiKeyHeader, apiKey, expirationDate, remove, ModelState.IsValid), token);
        return ConfigurationResponse(projectId, serverId, result);
    }

    private IActionResult ConfigurationResponse(
        Guid projectId, Guid serverId, ProjectMcpOperationResult result, string tab = "configurations")
    {
        if (result.NotFound) return NotFound();
        TempData["ProjectMcpServerCredentialNoticeError"] = !result.Success;
        TempData["ProjectMcpServerCredentialNotice"] = result.Message;
        return RedirectToAction(nameof(Profile), new { serverId, projectId, tab });
    }
}
