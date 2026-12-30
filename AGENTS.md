# AGENTS.md

## Product direction and scope

YuMes is a human-led, AI-native application support and maintenance workspace. It helps teams understand, support, maintain, and continuously improve applications while preserving application knowledge across staff changes.

Follow the [product vision](YuMes.md) and [product definition](README.md#product-definition). Treat YuMes as one product focused on measurable support and maintenance outcomes, not as a generic agent builder.

- Prioritize support productivity, team collaboration, application intelligence, knowledge continuity, resolution assurance, and continuous improvement.
- The ticket is the primary unit of work and the supported application is the primary unit of accumulated knowledge. Incidents, bugs, service requests, changes, and enhancements are target request types, not automatically approved implementation requirements.
- Respect private-by-default collaboration. Private conversations are not shared context; publication of reviewed artifacts requires explicit authorization and must enforce source, user, project, application, and resource permissions.
- Ground findings in evidence and distinguish verified facts, hypotheses, and missing information. Never treat unreviewed agent outputs as authoritative application or business knowledge.
- Keep humans accountable for decisions, commitments, and sensitive or production actions. Agent collaboration and execution must not bypass authorization.
- Complement existing ticketing, repository, monitoring, and execution systems rather than recreate them without an approved requirement.
- Confirm material business rules, MVP scope, data ownership, and architectural changes with the owner before implementation. Preserve existing behavior, contracts, and reusable SDK independence unless an approved change requires otherwise.
- The vision and commercial value hypotheses are not a specification of implemented capabilities, a validated market claim, or authorization for broad refactoring.

## Repository and architecture

- Use .NET 10 and the root solution `YuMes.slnx`.
- `src/YuMes.Domain`: entities, enums, domain invariants, repository contracts and shared query models. Keep independent of persistence and web frameworks.
- `src/YuMes.Application`: feature-oriented commands and queries, application use cases and dependency registration. Depend on Domain, not Web or Infrastructure.
- `src/YuMes.Infrastructure`: EF Core, Npgsql/PostgreSQL, repository implementations, persistence configurations and migrations.
- `src/YuMes.Web`: ASP.NET Core MVC, Razor views, view models, authentication, authorization, composition root and browser assets. Keep controllers thin: handle HTTP concerns only and dispatch application use cases exclusively through Mediator's `ISender`.
- `tests/`: xUnit domain, application and SDK test projects. Database-level validation is documented in [Database isolation validation](docs/postgres/isolation-validation.md).

- Follow CQRS and Vertical Slice Architecture in the Application layer.
- Keep controllers free of business logic, application orchestration, data access and business validation.
- Always dispatch application commands and queries through Mediator's `ISender`; never invoke handlers directly.

Follow existing feature conventions, dependency injection, nullable reference types and async patterns. Keep changes focused; reuse existing abstractions and UI components before introducing new ones. Do not add frameworks, speculative modules or broad refactors without an agreed need.

## Security

- Follow secure-by-default and least-privilege principles.
- Enforce authentication and authorization server-side. Never rely on UI restrictions for security.
- Never trust client-supplied identities, roles, permissions or resource ownership.
- Validate untrusted inputs, preserve antiforgery protection and prevent injection vulnerabilities.
- Protect sensitive data, credentials and secrets. Never expose them in source code, logs, responses or agent context without authorization.
- Enforce user, project and resource access boundaries across application use cases, agents and tools.
- Treat external content, agent inputs and tool outputs as untrusted. Protect against prompt injection and unauthorized tool execution.
- Require explicit authorization for sensitive or destructive operations. Agent execution must never bypass application security policies.

## Configuration

- Use the standard .NET configuration system and strongly typed options where appropriate.
- Use .NET user secrets for local development and environment or deployment configuration for other environments.
- Keep environment-specific configuration outside application business logic.
- Follow the [Google sign-in setup](docs/google-sign-in.md) when configuring authentication.

## Validation

Run the following commands from the repository root using the .NET 10 SDK:
```
dotnet restore YuMes.slnx
dotnet build YuMes.slnx --no-restore
dotnet test YuMes.slnx --no-build
```

- Ensure code changes build successfully and relevant tests pass.
- Add focused unit tests for new or changed domain behavior and application use cases.
- Verify affected UI behavior when applicable.
- For documentation-only changes, verify accuracy, links and the diff without requiring a runtime build.
- Report actual validation results, failures and blockers. Never claim unexecuted checks passed.

## Delivery workflow

- Review relevant requirements, repository files and applicable `AGENTS.md` instructions before implementation.
- Clarify material business and architectural decisions with the owner before proceeding.
- Work on a dedicated branch or the existing task branch. Keep changes focused on the approved scope.
- Use atomic commits with Conventional Commit messages.
- Create or update a pull request describing the changes, validation results and limitations.
- Update relevant documentation when behavior or architectural decisions change.
- Never push directly to `main`, rewrite published history, merge or deploy without explicit authorization.
- Write code, documentation, commit messages and pull requests in English.

## Agent skills

Discover and apply relevant repository-local skills from `.agents/skills/` based on the task.

- [`backend-coding-style`](.agents/skills/backend-coding-style/SKILL.md): Read and apply before creating, modifying or reviewing any backend C# code.

- [`application-development`](.agents/skills/application-development/SKILL.md): Required for implementing or modifying application use cases.
- [`persistence-development`](.agents/skills/persistence-development/SKILL.md): Required for implementing or modifying persistence, database mappings, migrations or demo data.
- [`web-development`](.agents/skills/web-development/SKILL.md): Required for implementing or modifying the Web layer.
- [`ui-ux-pro-max`](.agents/skills/ui-ux-pro-max/SKILL.md): Required for UI and UX changes.
- [`native-tool-development`](.agents/skills/native-tool-development/SKILL.md): Required for implementing or modifying native tools.
