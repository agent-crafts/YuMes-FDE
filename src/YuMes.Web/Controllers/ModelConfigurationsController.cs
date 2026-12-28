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
    public async Task<IActionResult> Edit(Guid? id, CancellationToken token)
    {
        ModelConfigurationForm form;
        if (id is null)
        {
            form = new();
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
                IsEnabled = model.IsEnabled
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
            return await ShowIndexWithFormAsync(form, token);
        }

        var result = await sender.Send(new SaveModelConfigurationCommand(
            form.Id, form.Provider, form.ModelId, form.DisplayName, form.Efforts,
            form.TemperatureSupport, form.IsEnabled), token);

        if (result == ModelConfigurationSaveResult.Saved)
        {
            TempData["ModelNotice"] = "Model configuration saved.";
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
        return await ShowIndexWithFormAsync(form, token);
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
