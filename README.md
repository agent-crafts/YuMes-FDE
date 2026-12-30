# YuMes ASI

**Application Support Intelligence — AI-native application support and maintenance workspace.**

YuMes helps teams understand, support, maintain, and continuously improve software applications.

## Product definition

YuMes is a human-led workspace designed to improve support team productivity, retain application knowledge, and reduce the cost and risk of maintaining software.

The ticket is the primary unit of work; the supported application is the primary unit of accumulated application knowledge. Supported request types in the product vision include incidents, bug reports, service requests, change requests, and enhancements.

![Traditional Support versus YuMes ASI](docs/images/agentic/yumes-support-comparison.svg)

The [product vision](YuMes.md) describes the core product pillars, operating model, privacy and collaboration, product positioning, success criteria, and target market. Intended capabilities are not a claim of implemented functionality or a committed MVP scope.

## Operating Model

| Stage | Intended experience |
| --- | --- |
| Understand and investigate | Connect request context, application evidence, previous requests, and business documentation. |
| Collaborate and resolve | Explore solutions, share findings, and delegate approved work while retaining human control. |
| Validate and learn | Review resolutions and preserve approved findings, decisions, business rules, and verified solutions. |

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

## Product principles

- Human-led assistance with accountability for decisions, external commitments, and sensitive actions.
- Private by default, collaborative by design: share selected, reviewed artifacts through explicit authorization.
- Enforce permissions, source confidentiality, and tenant isolation server-side.
- Ground findings in attributable evidence and distinguish verified facts, assumptions, and unknowns.
- Complement existing work systems and favor bounded, verifiable agent execution.

## Engineering architecture and progress

YuMes uses .NET 10, ASP.NET Core MVC, PostgreSQL, Microsoft Agent Framework, and Microsoft.Extensions.AI. Its reusable [YuMes.Agentic SDK](sdk/README.md) separates application-facing contracts from framework and provider details and remains independent of the product domain.

Existing engineering capabilities, including projects, agents, integrations, tools, and runtime components, remain foundations to evaluate for the new direction. The product pivot does not authorize changes to runtime or persistence contracts, or an implementation-wide rename. Detailed product scope and architecture changes require separate approval.

## Learning and engineering

See the [Agentic AI Engineering Handbook](learning-hub/handbook/README.md), [progress tracker](learning-hub/handbook/outline.md), and [repository engineering instructions](AGENTS.md).

## Development

Use the .NET 10 SDK from the repository root:

```sh
dotnet restore YuMes.slnx
dotnet build YuMes.slnx --no-restore
dotnet test YuMes.slnx --no-build
```

See [PostgreSQL configuration](docs/postgres/postgresql.md) for database setup and migrations. Keep credentials outside source control.
