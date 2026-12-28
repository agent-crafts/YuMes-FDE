using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Application.ModelConfigurations.Commands;
using YuMes.Application.ModelConfigurations.Queries;
using YuMes.Web.Authentication;
using YuMes.Web.ViewModels.ModelConfigurations;

namespace YuMes.Web.Controllers;

[Authorize(Policy = YuMesAuthentication.OwnerPolicy)]
[AutoValidateAntiforgeryToken]
public sealed class ModelConfigurationsController(ISender sender) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token)
    {
        var models = await sender.Send(new ListModelConfigurationsQuery(), token);
        return models is null ? NotFound() : View(models);
    }

    [HttpGet]
    public async Task<IActionResult> Profile(Guid id, CancellationToken token)
    {
        var profile = await sender.Send(new GetModelConfigurationProfileQuery(id), token);
        return profile is null ? NotFound() : View(profile);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid? id, bool returnToProfile, CancellationToken token)
    {
        ModelConfigurationForm form;
        if (id is null)
        {
            form = new() { ReturnToProfile = returnToProfile };
        }
        else
        {
            var model = await sender.Send(new GetModelConfigurationQuery(id.Value), token);
            if (model is null)
            {
                return NotFound();
            }

            form = new ModelConfigurationForm
            {
                Id = model.Id,
                Provider = model.Provider,
                ModelId = model.ModelId,
                DisplayName = model.DisplayName,
                Efforts = model.Efforts,
                TemperatureSupport = model.TemperatureSupport,
                IsEnabled = model.IsEnabled,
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
    public async Task<IActionResult> Save([FromForm] ModelConfigurationForm form, CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            if (form.ReturnToProfile && form.Id is not null)
            {
                return await ShowProfileWithFormAsync(form, token);
            }

            return await ShowIndexWithFormAsync(form, token);
        }

        var result = await sender.Send(new SaveModelConfigurationCommand(
            form.Id, form.Provider, form.ModelId, form.DisplayName, form.Efforts,
            form.TemperatureSupport, form.IsEnabled), token);

        if (result == ModelConfigurationSaveResult.Saved)
        {
            TempData["ModelNotice"] = "Model configuration saved.";
            TempData["ModelNoticeError"] = false;
            if (form.ReturnToProfile && form.Id is Guid modelId)
            {
                return RedirectToAction(nameof(Profile), new { id = modelId });
            }

            return RedirectToAction(nameof(Index));
        }

        if (result == ModelConfigurationSaveResult.NotFound)
        {
            return NotFound();
        }

        ModelState.AddModelError(string.Empty, result switch
        {
            ModelConfigurationSaveResult.Duplicate => "This provider and model ID are already configured.",
            ModelConfigurationSaveResult.Invalid => "Check the model identifier and capabilities.",
            _ => "The configuration changed. Reload and try again."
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

        var result = await sender.Send(new SetModelAvailabilityCommand(id, isEnabled.Value, confirmationName), token);
        if (result == ModelConfigurationSaveResult.NotFound)
        {
            return NotFound();
        }

        TempData["ModelNotice"] = result switch
        {
            ModelConfigurationSaveResult.Saved => "Model availability updated.",
            ModelConfigurationSaveResult.Invalid => "The model identifier must match exactly.",
            _ => "The configuration changed. Reload and try again."
        };
        TempData["ModelNoticeError"] = result != ModelConfigurationSaveResult.Saved;
        return RedirectToAction(nameof(Profile), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id, [FromForm] string? confirmationName, CancellationToken token)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        var result = await sender.Send(new DeleteModelConfigurationCommand(id, confirmationName), token);
        if (result == ModelConfigurationDeleteResult.Deleted)
        {
            TempData["ModelNotice"] = "Model configuration deleted.";
            TempData["ModelNoticeError"] = false;
            return RedirectToAction(nameof(Index));
        }

        if (result == ModelConfigurationDeleteResult.NotFound)
        {
            return NotFound();
        }

        TempData["ModelNotice"] = result switch
        {
            ModelConfigurationDeleteResult.InUse =>
                "This model is used by agent versions and cannot be deleted. Disable it instead.",
            ModelConfigurationDeleteResult.ConfirmationMismatch => "The model identifier must match exactly.",
            _ => "The configuration changed. Reload and try again."
        };
        TempData["ModelNoticeError"] = true;
        return RedirectToAction(nameof(Profile), new { id });
    }

    private async Task<IActionResult> ShowProfileWithFormAsync(ModelConfigurationForm form, CancellationToken token)
    {
        if (form.Id is not Guid id)
        {
            return NotFound();
        }

        var profile = await sender.Send(new GetModelConfigurationProfileQuery(id), token);
        if (profile is null)
        {
            return NotFound();
        }

        ViewData["OpenModelForm"] = form;
        return View("Profile", profile);
    }

    private async Task<IActionResult> ShowIndexWithFormAsync(ModelConfigurationForm form, CancellationToken token)
    {
        var models = await sender.Send(new ListModelConfigurationsQuery(), token);
        if (models is null)
        {
            return NotFound();
        }

        ViewData["OpenModelForm"] = form;
        return View("Index", models);
    }
}
