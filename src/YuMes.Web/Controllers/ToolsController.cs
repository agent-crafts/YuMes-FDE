using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Application.Tools.Commands;
using YuMes.Application.Tools.Native.Commands;
using YuMes.Application.Tools.Native.Queries;
using YuMes.Application.Tools.Queries;
using YuMes.Domain.Enums;
using YuMes.Web.Authentication;
using YuMes.Web.Consts;

namespace YuMes.Web.Controllers;

[Authorize(Policy = YuMesAuthentication.ProjectManagementPolicy)]
[Route("studio/tools")]
public sealed class ToolsController(ISender sender) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token, ToolType type = ToolType.Mcp, Guid? serverId = null, Guid? projectId = null)
    {
        if (!ModelState.IsValid || !Enum.IsDefined(type)) return BadRequest();
        var result = await sender.Send(new GetToolCatalogQuery(type, serverId, projectId, User.IsInRole("Owner")), token);
        if (result is null) return NotFound();
        ViewData["ToolProject"] = result.Project;
        return View(result.Catalog);
    }

    [Authorize(Policy = YuMesAuthentication.OwnerPolicy)]
    [HttpGet("native/available")]
    public async Task<IActionResult> AvailableNative(CancellationToken token)
    {
        Response.Headers.CacheControl = "no-store";
        return PartialView("Forms/_NativeToolForm", await sender.Send(new DiscoverNativeToolsQuery(), token));
    }

    [Authorize(Policy = YuMesAuthentication.OwnerPolicy)]
    [HttpPost("native/register"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterNative(string[] selected, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest();
        if (!await sender.Send(new RegisterNativeToolsCommand(selected ?? []), token))
            return Conflict(ToolControllerMessages.ToolsUnavailableAlreadyRegistered);
        TempData["ToolNotice"] = ToolControllerMessages.NativeToolsRegistered;
        return Ok(new { redirect = Url.Action(nameof(Index), new { type = "Native" }) });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Profile(Guid id, CancellationToken token, Guid? projectId = null)
    {
        var result = await sender.Send(new GetToolProfileQuery(id, projectId, User.IsInRole("Owner")), token);
        if (result is null) return NotFound();
        ViewData["ToolProject"] = result.Project;
        return View(result.Profile);
    }
    [Authorize(Policy = YuMesAuthentication.OwnerPolicy)]
    [HttpPost("{id:guid}/user-permissions")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UserPermissions(Guid id, [FromForm] UserRole[] roles, CancellationToken token, Guid? projectId = null, string? tab = null)
    {
        if (!ModelState.IsValid) return BadRequest();
        var result = await sender.Send(new SetToolUserPermissionsCommand(id, roles ?? []), token);
        if (result == SetToolPermissionsResult.NotFound) return NotFound();
        if (result == SetToolPermissionsResult.Invalid) return BadRequest();
        if (result == SetToolPermissionsResult.Conflict) return Conflict(ToolControllerMessages.PermissionsChangedConcurrentlyReloadRetry);
        TempData["ToolNotice"] = ToolControllerMessages.UserPermissionsSaved;
        return RedirectToAction(nameof(Profile), new { id, projectId, tab });
    }
    [Authorize(Policy = YuMesAuthentication.OwnerPolicy)]
    [HttpPost("{id:guid}/rename")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rename(Guid id, [FromForm] string? displayName, CancellationToken token, Guid? projectId = null)
    {
        if (!ModelState.IsValid) return BadRequest();
        var result = await sender.Send(new RenameToolCommand(id, displayName), token);
        if (result == ToolManagementResult.NotFound) return NotFound();
        TempData["ToolNoticeError"] = result != ToolManagementResult.Saved;
        TempData["ToolNotice"] = result switch
        {
            ToolManagementResult.Saved => ToolControllerMessages.ToolDisplayNameSaved,
            ToolManagementResult.Invalid => ToolControllerMessages.EnterValidDisplayName,
            _ => ToolControllerMessages.Changed
        };
        return RedirectToAction(nameof(Profile), new { id, projectId });
    }

    [Authorize(Policy = YuMesAuthentication.OwnerPolicy)]
    [HttpPost("{id:guid}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, [FromForm] string? confirmationName,
        CancellationToken token, Guid? projectId = null)
    {
        if (!ModelState.IsValid) return BadRequest();
        var result = await sender.Send(new DeleteToolCommand(id, confirmationName), token);
        if (result == ToolManagementResult.Forbidden) return Forbid();
        if (result == ToolManagementResult.NotFound) return NotFound();
        if (result == ToolManagementResult.Invalid) return BadRequest();
        if (result == ToolManagementResult.Conflict) return Conflict(ToolControllerMessages.Changed);
        if (result == ToolManagementResult.InUse)
        {
            TempData["ToolNotice"] = ToolControllerMessages.AssignedToAgents;
            TempData["ToolNoticeError"] = true;
            return RedirectToAction(nameof(Profile), new { id, projectId });
        }
        if (result == ToolManagementResult.ConfirmationMismatch)
        {
            TempData["ToolNotice"] = ControllerMessages.ToolNameMustMatch;
            TempData["ToolNoticeError"] = true;
            return RedirectToAction(nameof(Profile), new { id, projectId });
        }

        TempData["ToolNotice"] = ToolControllerMessages.Deleted;
        return RedirectToAction(nameof(Index), new { projectId });
    }
}
