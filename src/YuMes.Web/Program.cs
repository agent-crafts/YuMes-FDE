using YuMes.Application.AiUsage;
using YuMes.Domain.Repositories;
using Mediator;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using YuMes.Agentic;
using YuMes.Application;
using YuMes.Application.McpServers.Queries;
using YuMes.Infrastructure;
using YuMes.Domain.Services;
using YuMes.Web.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = false;
});
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddApplication();
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.Assemblies = [typeof(ListMcpServersByStatusQuery)];
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IApplicationContext, HttpApplicationContext>();
builder.Services.AddScoped<McpRegistrationTicketProtector>();
builder.Services.AddAgenticAI(options =>
{
    options.UseOpenAI(
        builder.Configuration["AgenticAI:OpenAI:ApiKey"],
        builder.Configuration["AgenticAI:OpenAI:DefaultModel"]);

    options.UseRunTimeout(TimeSpan.FromMinutes(2));

    options.UseExecutionBudget(budget => budget.MaxToolInvocations = 10);
});

builder.Services.AddAiUsageLimits();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddYuMesAuthentication(builder.Configuration);

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

    await next(context);
});
app.UseStatusCodePagesWithReExecute("/account/http-status/{0}");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true)
    {
        context.Response.Headers.CacheControl = "no-store";
    }

    // Canonicalize MVC page URLs while preserving query values and non-GET requests.
    var path = context.Request.Path.Value;
    if ((HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method)) &&
        context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>() is not null &&
        path is not null && path.Any(character => character is >= 'A' and <= 'Z'))
    {
        var lowercasePath = new PathString(string.Concat(path.Select(character =>
            character is >= 'A' and <= 'Z' ? char.ToLowerInvariant(character) : character)));
        var location = context.Request.PathBase.Add(lowercasePath).ToUriComponent() +
            context.Request.QueryString.ToUriComponent();
        context.Response.Redirect(location, permanent: true, preserveMethod: true);
        return;
    }

    await next(context);
});
app.UseMiddleware<ProjectContextMiddleware>();
app.Use(async (context, next) =>
{
    var reservations = context.RequestServices.GetRequiredService<AiUsageReservations>();
    var completed = false;
    try
    {
        await next(context);
        completed = context.Response.StatusCode < 400 && !context.RequestAborted.IsCancellationRequested;
    }
    finally
    {
        if (!completed && reservations.Entries.Count > 0)
        {
            var usage = context.RequestServices.GetRequiredService<IAiUsageRepository>();
            foreach (var entry in reservations.Entries)
            {
                try
                {
                    await usage.ReleaseAsync(entry, CancellationToken.None);
                }
                catch (Exception exception)
                {
                    app.Logger.LogWarning(exception, "Could not release an AI usage reservation.");
                }
            }
        }
    }
});
app.MapStaticAssets();
app.MapControllerRoute("overview", "overview", new { controller = "Home", action = "Index" });
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}")
    .RequireAuthorization();
app.Run();

public partial class Program { }