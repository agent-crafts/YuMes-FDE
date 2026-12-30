# YuMes ASI

**Application Support Intelligence — AI-native application support and maintenance workspace.**

YuMes helps software support and maintenance teams understand applications, investigate and resolve requests, collaborate securely, and preserve knowledge so each resolved ticket improves future work.

## Product definition

YuMes is a human-led workspace for application support and maintenance teams. The initial market focus is software services, outsourcing, managed service providers, and enterprise teams responsible for maintaining applications.

The product aims to improve support productivity, team collaboration, application understanding, knowledge continuity, resolution quality, and continuous application improvement. Its value is measured through business outcomes rather than the number of agents or generated outputs.

The ticket is the primary unit of work; the supported application is the primary unit of accumulated knowledge. The intended request scope includes incidents, bugs, service requests, change requests, and enhancements.

See the [product vision](YuMes.md) for the target market, commercial value hypotheses, working model, privacy principles, and success criteria. Target capabilities are not a claim of implemented functionality or a committed MVP.

## Target experience

| Stage | Intended support |
| --- | --- |
| Understand | Clarify a request and retrieve relevant application context. |
| Investigate | Examine authorized tickets, code, documents, and operational evidence; identify possible causes and impact. |
| Collaborate | Share reviewed findings, coordinate investigations, and hand over work without publishing private conversations. |
| Resolve | Prepare and perform bounded, authorized work with appropriate human accountability. |
| Validate | Check resolution evidence against the request and flag uncertainty. |
| Learn | Capture approved findings, decisions, verified solutions, and business knowledge for future work. |

YuMes aims to preserve application understanding when staff change, including undocumented business rules discovered in legacy systems. Evidence, hypotheses, and verified knowledge must remain distinguishable.

## System boundary

YuMes complements existing systems rather than replacing them.

| YuMes-owned target capabilities | External systems of record and execution |
| --- | --- |
| Support work experience, investigation context, collaboration and handover | Ticketing and service management systems |
| Reviewed artifacts, application knowledge, decisions and evidence | Repositories, approved documents and knowledge sources |
| Agent configuration, bounded delegated work and approvals | Authorized APIs, MCP tools, CI/CD and operational systems |
| Support workflow insights and outcome evaluation | Logs, monitoring systems and business metrics |

Specific integrations, ownership of synchronized records, application-to-project mapping, and detailed boundaries remain design decisions. YuMes should not recreate Jira, Azure DevOps, GitHub, a monitoring platform, or an IDE.

## Product principles

- Human-led, outcome-focused agentic assistance rather than unsupervised autonomy.
- Private by default, collaborative by design: publish reviewed artifacts with explicit authorization rather than expose private conversations.
- Enforce application, project, user, resource, and tool permissions server-side; preserve source confidentiality and tenant isolation.
- Ground findings in attributable evidence and distinguish verified facts, assumptions, and unknowns.
- Preserve human accountability for decisions, external commitments, production changes, and sensitive actions.
- Reuse existing tools and engineering foundations; prefer bounded, verifiable workflows over unnecessary complexity.
- Evaluate real outcomes such as resolution time, rework, cost, knowledge reuse, continuity, and human review burden.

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
