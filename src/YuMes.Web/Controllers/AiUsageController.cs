using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Application.AiUsage;

namespace YuMes.Web.Controllers;

[Authorize]
[Route("ai-usage")]
public sealed class AiUsageController(ISender sender) : Controller
{
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken token)
    {
        Response.Headers.CacheControl = "no-store";
        var status = await sender.Send(new GetMyAiUsageQuery(), token);
        return status is null ? Forbid() : Json(status);
    }
}
