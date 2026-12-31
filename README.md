# YuMes ASI

**Application Support Intelligence — AI-native application support and maintenance workspace.**

YuMes helps teams understand, support, maintain, and continuously improve software applications.

## Product definition

YuMes is a human-led workspace designed to improve support team productivity, retain application knowledge, and reduce the cost and risk of maintaining software.

The ticket is the primary unit of work; the supported application is the primary unit of accumulated application knowledge. Supported request types in the product vision include incidents, bug reports, service requests, change requests, and enhancements.

![Traditional Support versus YuMes ASI](docs/images/agentic/yumes-support-comparison.svg)

The [product vision](YuMes.md) describes the core product pillars, operating model, privacy and collaboration, product positioning, success criteria, and target market. Intended capabilities are not a claim of implemented functionality or a committed MVP scope.

## Operating Model

- **Understand and investigate** — Connect request context, application evidence, previous requests, and business documentation.
- **Collaborate and resolve** — Explore solutions, share findings, and delegate approved work while retaining human control.
- **Validate and learn** — Review resolutions and preserve approved findings, decisions, business rules, and verified solutions.

Each request follows a flexible journey. Reviewed, authorized knowledge can be reused in future investigations and handovers.

## System boundary

YuMes complements existing systems rather than replacing them.

| YuMes-owned target capabilities | External systems of record and execution |
| --- | --- |
| Support work experience, investigation context, collaboration and handover | Ticketing and service management systems |
| Reviewed artifacts, application knowledge, decisions and evidence | Repositories, approved documents and knowledge sources |
| Agent configuration, bounded delegated work and approvals | Authorized APIs, MCP tools, CI/CD and operational systems |
| Support workflow insights and outcome evaluation | Logs, monitoring systems and business metrics |

Specific integrations, ownership of synchronized records, and application-to-project mapping remain design decisions.

## Ask YuMes

Ask YuMes is an in-app guide for signed-in users. Open **Ask YuMes** in the header to
ask what YuMes does, where to find a feature, or how to use it. Follow-up questions
use the current chat context. Closing the window clears the conversation from the
page. The application does not save a chat history.

The guide answers from this README. It does not inspect project records, execute
tools, change settings, or grant access. Available navigation depends on the
user's role and project assignments. Model responses may be incomplete, and the
guide should say when the README does not cover a question.

### Workspace navigation

- **Overview** shows the support team workspace and directory-based status.
  Activity tracking and approval requests are not connected in the overview yet.
- **Projects / Project Details** opens the projects available to the user.
  Authorized managers can review project agents, integrations and members.
- **Teams** opens the organization chart for users with team management access.
- **Agent Studio** provides Agents, Tools and Integrations for authorized users.
  Open an agent profile to review its configuration and assigned tools.
  Use Playground where available to test an agent.
- **Administration** provides Users, Models and Disciplines for workspace owners.
- **Skills** and **Workflows** currently show planned capabilities.

### Getting started

1. Open **Overview** to see the team directory status and the virtual support team.
   Select a teammate to inspect the available directory details.
2. Use **Projects** or **Project Details** to open a project you can access.
   Managers can review its assigned agents, integrations and members.
3. In **Agent Studio**, open **Agents** to review an agent's discipline,
   configuration and assigned tools. Use the profile's edit and version controls
   when your role allows them. Open **Playground** where available to test an agent.
4. Open **Integrations** to review connections and their tools. Project managers
   can manage project connection settings where authorized. **Tools** shows the
   tool catalog and the agents associated with each tool.
5. Workspace owners can use **Administration** to manage users, models and
   disciplines. Use the relevant profile to review details and available actions.

If a page or action is unavailable, check your role and project assignment with
the workspace owner. Ask YuMes cannot change permissions or verify live records.

The README is embedded in the application at build time. Rebuild after editing
this guide so Ask YuMes uses the updated reference.

## Engineering architecture

YuMes is built with .NET 10, ASP.NET Core MVC, EF Core, and PostgreSQL. The application follows a clean architecture with CQRS and vertical slices in the Application layer.

- **Domain** — Entities, business rules, and repository contracts.
- **Application** — Commands, queries, and application use cases.
- **Infrastructure** — Persistence, repository implementations, and external integrations.
- **Web** — MVC controllers, Razor views, authentication, and dependency composition. Controllers dispatch use cases through Mediator's `ISender`.

The reusable [YuMes.Agentic SDK](sdk/README.md) builds on Microsoft Agent Framework, Microsoft.Extensions.AI, and MCP. It provides agent execution and tool integration primitives independently of the YuMes product domain. The host application owns identity, authorization, persistence, and business validation.

The existing projects, agents, integrations, and runtime components provide an engineering foundation for the application support direction. Changes to runtime contracts, persistence, and product architecture require separate approval.

## Product milestones, learning and engineering

See [MILESTONES.md](MILESTONES.md) for incremental product releases and engineering mastery criteria.

See the [Agentic AI Engineering Handbook](learning-hub/handbook/README.md), [progress tracker](learning-hub/handbook/outline.md), and [repository engineering instructions](AGENTS.md).

## Development

Use the .NET 10 SDK from the repository root:

```sh
dotnet restore YuMes.slnx
dotnet build YuMes.slnx --no-restore
dotnet test YuMes.slnx --no-build
```

See [PostgreSQL configuration](docs/postgres/postgresql.md) for database setup and migrations. Keep credentials outside source control.
