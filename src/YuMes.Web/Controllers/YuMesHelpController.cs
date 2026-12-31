using YuMes.Application.AiUsage;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Agentic.Core;
using YuMes.Application.AskYuMes.Commands;

namespace YuMes.Web.Controllers;

[Authorize]
public sealed class YuMesHelpController(ISender sender, ILogger<YuMesHelpController> logger) : Controller
{
    [HttpPost("/ask-yumes")]
    public async Task<IActionResult> Ask([FromBody] AskYuMesInput? input, CancellationToken token)
    {
        if (input is null)
        {
            return BadRequest(new { error = "A question is required." });
        }

        try
        {
            var answer = await sender.Send(new AskYuMesCommand(input.Question, input.History), token);
            return answer is null
                ? BadRequest(new { error = "Enter a question within the allowed length." })
                : Json(answer);
        }
        catch (AiUsageDeniedException exception)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new { error = exception.Message });
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogWarning("Ask YuMes failed with {ExceptionType}", exception.GetType().Name);
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { error = "YuMes assistance is unavailable right now. Please try again." });
        }
    }
}

public sealed record AskYuMesInput(string? Question, IReadOnlyList<AgentConversationTurn>? History);
