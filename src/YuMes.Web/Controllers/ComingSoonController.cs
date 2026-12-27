using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Web.ViewModels.Workspace;

namespace YuMes.Web.Controllers;

[Authorize]
public sealed class ComingSoonController : Controller
{
    [HttpGet]
    public IActionResult Approvals() => Preview(
        "Approvals", "approvals",
        "Review requests that need your decision before an agent can proceed.",
        "See the project, agent, proposed action and expected impact for each request.",
        "Approve, reject or request changes when you have permission.",
        "Review the decision history and the person accountable for each decision.");

    [HttpGet]
    public IActionResult AgentRuns() => Preview(
        "Agent Runs", "workflow",
        "Follow the executions you initiate or delegate to agents.",
        "Track each run's status, project, agent and start time.",
        "Inspect results and failure details for runs you can access.",
        "Find runs waiting for a human decision.");

    [HttpGet]
    public IActionResult Deliverables() => Preview(
        "Deliverables", "reports",
        "Find the reports, documents and other outputs produced through your project work.",
        "Browse outputs by project, agent and review status.",
        "Open a deliverable and trace it back to its originating run.",
        "Review and reuse outputs you are authorized to access.");

    [HttpGet]
    public IActionResult WorkQueue() => Preview(
        "Work Queue", "work",
        "Track work assigned to you and follow tasks you delegate to agents.",
        "See tasks by status, priority and project.",
        "Switch between a task list and a board grouped by status.",
        "Open a task to review its owner, progress and related agent runs.");

    [HttpGet]
    [Authorize(Roles = "Owner")]
    public IActionResult Skills() => Preview(
        "Skills", "memory",
        "Manage reusable guidance and capabilities that agents can draw on.",
        "Browse a catalog of reusable skills.",
        "Review a skill's instructions and intended use.",
        "Manage which agents can use a skill.");

    [HttpGet]
    [Authorize(Roles = "Owner")]
    public IActionResult Workflows() => Preview(
        "Workflows", "workflow",
        "Define repeatable sequences of work involving people and agents.",
        "Describe workflow steps and their dependencies.",
        "Identify steps that require human review.",
        "Review workflow definitions before making them available.");

    [HttpGet]
    [Authorize(Roles = "Owner")]
    public IActionResult AuditLogs() => Preview(
        "Audit Logs", "reports",
        "Review an accountable record of significant workspace and project actions.",
        "Filter events by actor, project, action and date.",
        "Inspect the outcome and relevant resource for each event.",
        "Review records within your authorized scope.");

    private ViewResult Preview(string title, string icon, string description, params string[] capabilities) =>
        View("Index", new ComingSoonPage(title, icon, description, capabilities));
}
