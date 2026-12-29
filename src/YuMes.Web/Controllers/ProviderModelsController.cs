using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Application.Consts;
using YuMes.Application.ProviderModels.Commands;
using YuMes.Application.ProviderModels.Queries;
using YuMes.Web.Authentication;
using YuMes.Web.Consts;
using YuMes.Web.ViewModels.ProviderModels;

namespace YuMes.Web.Controllers;

[Authorize(Policy = YuMesAuthentication.OwnerPolicy)]
[AutoValidateAntiforgeryToken]
public sealed class ProviderModelsController(ISender sender) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token)
    {
        var models = await sender.Send(new ListProviderModelsQuery(), token);
        return models is null ? NotFound() : View(models);
    }

    [HttpGet]
    public async Task<IActionResult> Profile(Guid id, CancellationToken token)
    {
        var profile = await sender.Send(new GetProviderModelProfileQuery(id), token);
        return profile is null ? NotFound() : View(profile);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid? id, bool returnToProfile, CancellationToken token)
    {
        ProviderModelForm form;
        if (id is null)
        {
            form = new() { ReturnToProfile = returnToProfile };
        }
        else
        {
            var model = await sender.Send(new GetProviderModelQuery(id.Value), token);
            if (model is null)
            {
                return NotFound();
            }

            form = new ProviderModelForm
            {
                Id = model.Id,
                Provider = model.Provider,
                ModelId = model.ModelId,
                DisplayName = model.DisplayName,
                Efforts = model.Efforts,
                TemperatureSupport = model.TemperatureSupport,
                ReturnToProfile = returnToProfile
            };
        }

        Response.Headers.CacheControl = "no-store";
        Response.Headers.Vary = "X-YuMes-Model-Dialog";
        return Request.Headers["X-YuMes-Model-Dialog"] == "1"
            ? PartialView("_ModelForm", form)
            : View(form);
    }

    [HttpPost]
    public async Task<IActionResult> Save([FromForm] ProviderModelForm form, CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            if (form.ReturnToProfile && form.Id is not null)
            {
                return await ShowProfileWithFormAsync(form, token);
            }

            return await ShowIndexWithFormAsync(form, token);
        }

        var result = await sender.Send(new SaveProviderModelCommand(
            form.Id, form.Provider, form.ModelId, form.DisplayName, form.Efforts,
            form.TemperatureSupport), token);

        if (result == ProviderModelSaveResult.Saved)
        {
            TempData["ModelNotice"] = ProviderModelsControllerMessages.ModelSaved;
            TempData["ModelNoticeError"] = false;
            if (form.ReturnToProfile && form.Id is Guid modelId)
            {
                return RedirectToAction(nameof(Profile), new { id = modelId });
            }

            return RedirectToAction(nameof(Index));
        }

        if (result == ProviderModelSaveResult.NotFound)
        {
            return NotFound();
        }

        ModelState.AddModelError(string.Empty, result switch
        {
            ProviderModelSaveResult.Duplicate => ProviderModelsControllerMessages.ProviderModelIDAlreadyConfigured,
            ProviderModelSaveResult.Invalid => ProviderModelsControllerMessages.CheckModelIdentifierCapabilities,
            _ => ConfigurationMessages.Changed
        });
        if (form.ReturnToProfile && form.Id is not null)
        {
            return await ShowProfileWithFormAsync(form, token);
        }

        return await ShowIndexWithFormAsync(form, token);
    }

    [HttpPost]
    public async Task<IActionResult> SetAvailability(
        Guid id, [FromForm] bool? isEnabled, [FromForm] string? confirmationName, CancellationToken token)
    {
        if (id == Guid.Empty || isEnabled is null || !ModelState.IsValid)
        {
            return BadRequest();
        }

        var result = await sender.Send(new SetProviderModelAvailabilityCommand(id, isEnabled.Value, confirmationName), token);
        if (result == ProviderModelSaveResult.NotFound)
        {
            return NotFound();
        }

        TempData["ModelNotice"] = result switch
        {
            ProviderModelSaveResult.Saved => ProviderModelsControllerMessages.ModelAvailabilityUpdated,
            ProviderModelSaveResult.Invalid => ProviderModelsControllerMessages.ModelIdentifierMustMatchExactly,
            _ => ConfigurationMessages.Changed
        };
        TempData["ModelNoticeError"] = result != ProviderModelSaveResult.Saved;
        return RedirectToAction(nameof(Profile), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id, [FromForm] string? confirmationName, CancellationToken token)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        var result = await sender.Send(new DeleteProviderModelCommand(id, confirmationName), token);
        if (result == ProviderModelDeleteResult.Deleted)
        {
            TempData["ModelNotice"] = ProviderModelsControllerMessages.ModelDeleted;
            TempData["ModelNoticeError"] = false;
            return RedirectToAction(nameof(Index));
        }

        if (result == ProviderModelDeleteResult.NotFound)
        {
            return NotFound();
        }

        TempData["ModelNotice"] = result switch
        {
            ProviderModelDeleteResult.InUse =>
                ProviderModelsControllerMessages.ReassignAgentsDeletingDiscipline,
            ProviderModelDeleteResult.ConfirmationMismatch => ProviderModelsControllerMessages.ModelIdentifierMustMatchExactly,
            _ => ConfigurationMessages.Changed
        };
        TempData["ModelNoticeError"] = true;
        return RedirectToAction(nameof(Profile), new { id });
    }

    private async Task<IActionResult> ShowProfileWithFormAsync(ProviderModelForm form, CancellationToken token)
    {
        if (form.Id is not Guid id)
        {
            return NotFound();
        }

        var profile = await sender.Send(new GetProviderModelProfileQuery(id), token);
        if (profile is null)
        {
            return NotFound();
        }

        ViewData["OpenModelForm"] = form;
        return View("Profile", profile);
    }

    private async Task<IActionResult> ShowIndexWithFormAsync(ProviderModelForm form, CancellationToken token)
    {
        var models = await sender.Send(new ListProviderModelsQuery(), token);
        if (models is null)
        {
            return NotFound();
        }

        ViewData["OpenModelForm"] = form;
        return View("Index", models);
    }
}
