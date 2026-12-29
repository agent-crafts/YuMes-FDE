using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Application.Disciplines.Commands;
using YuMes.Application.Disciplines.Queries;
using YuMes.Domain.Repositories;
using YuMes.Web.Authentication;
using YuMes.Web.Consts;
using YuMes.Web.ViewModels.Disciplines;

namespace YuMes.Web.Controllers;

[Authorize(Policy = YuMesAuthentication.OwnerPolicy)]
[AutoValidateAntiforgeryToken]
public sealed class DisciplinesController(ISender sender) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token) =>
        View(await sender.Send(new ListDisciplinesQuery(), token));

    [HttpGet]
    public async Task<IActionResult> Profile(Guid id, CancellationToken token)
    {
        var discipline = await sender.Send(new GetDisciplineProfileQuery(id), token);
        return discipline is null ? NotFound() : View(discipline);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] DisciplineForm form, CancellationToken token)
    {
        if (!ModelState.IsValid)
            return Notice(DisciplinesControllerMessages.EnterValidDisciplineNameDescription, true);

        try
        {
            var result = await sender.Send(new CreateDisciplineCommand(form.Name, form.Description), token);
            return result == DisciplineSaveResult.Saved
                ? Notice(DisciplinesControllerMessages.DisciplineCreatedSuccessfully, false)
                : Notice(DisciplineError(result), true);
        }
        catch (ArgumentException)
        {
            return Notice(DisciplinesControllerMessages.InvalidDisciplineNameDescription, true);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Guid id, [FromForm] DisciplineForm form, CancellationToken token)
    {
        if (id == Guid.Empty) return BadRequest();
        if (ModelState.IsValid)
        {
            try
            {
                var result = await sender.Send(new UpdateDisciplineCommand(id, form.Name, form.Description), token);
                if (result == DisciplineSaveResult.Saved)
                    return Notice(DisciplinesControllerMessages.DisciplineUpdatedSuccessfully, false, id);
                if (result == DisciplineSaveResult.NotFound) return NotFound();
                ModelState.AddModelError(string.Empty, DisciplineError(result));
            }
            catch (ArgumentException)
            {
                ModelState.AddModelError(string.Empty, DisciplinesControllerMessages.InvalidDisciplineNameDescription);
            }
        }

        var discipline = await sender.Send(new GetDisciplineProfileQuery(id), token);
        if (discipline is null) return NotFound();
        ViewData["DisciplineForm"] = form;
        return View(nameof(Profile), discipline);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id, [FromForm] string? confirmationName, CancellationToken token)
    {
        if (id == Guid.Empty) return BadRequest();
        var result = await sender.Send(new DeleteDisciplineCommand(id, confirmationName), token);
        return result switch
        {
            DisciplineSaveResult.Saved => Notice(DisciplinesControllerMessages.DisciplineDeletedSuccessfully, false),
            DisciplineSaveResult.NotFound => NotFound(),
            _ => Notice(DisciplineError(result), true, id)
        };
    }

    private static string DisciplineError(DisciplineSaveResult result) => result switch
    {
        DisciplineSaveResult.ConfirmationMismatch => ControllerMessages.NameMustMatch,
        DisciplineSaveResult.NotFound => DisciplinesControllerMessages.DisciplineNotFound,
        DisciplineSaveResult.HasMembers => DisciplinesControllerMessages.ReassignActiveAgentsDeletingDiscipline,
        _ => DisciplinesControllerMessages.DisciplineChangedReloadTryAgain
    };

    private IActionResult Notice(string message, bool error, Guid? disciplineId = null)
    {
        TempData["DisciplineNotice"] = message;
        TempData["DisciplineNoticeError"] = error;
        return disciplineId.HasValue
            ? RedirectToAction(nameof(Profile), new { id = disciplineId.Value })
            : RedirectToAction(nameof(Index));
    }
}
