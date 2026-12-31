using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Application.AiUsage;
using YuMes.Domain.AiUsage;
using YuMes.Web.Authentication;

namespace YuMes.Web.Controllers;

[Authorize(Policy = YuMesAuthentication.OwnerPolicy)]
[Route("settings/users/{userId:guid}/ai-usage")]
public sealed class UserAiUsageController(ISender sender) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(Guid userId, CancellationToken token)
    {
        var status = await sender.Send(new GetUserAiUsageQuery(userId), token);
        if (status is null)
        {
            return NotFound();
        }

        return View(new UserAiUsageViewModel(userId, status.DailyLimit, status.Enabled, status.Used));
    }

    [HttpPost]
    public async Task<IActionResult> Index(Guid userId, [FromForm] UserAiUsageForm form, CancellationToken token)
    {
        if (!ModelState.IsValid || form.DailyLimit is < 0 or > AiUsagePolicy.MaximumDailyLimit)
        {
            return BadRequest();
        }

        var saved = await sender.Send(
            new UpdateUserAiUsageCommand(userId, form.DailyLimit, form.Enabled, form.ResetToday), token);
        if (!saved)
        {
            return NotFound();
        }

        TempData["AccessNotice"] = "AI usage settings saved.";
        return RedirectToAction("Index", "Users");
    }
}

public sealed record UserAiUsageViewModel(Guid UserId, int DailyLimit, bool Enabled, int Used);

public sealed class UserAiUsageForm
{
    public int DailyLimit { get; set; }
    public bool Enabled { get; set; }
    public bool ResetToday { get; set; }
}
