# YuMes ASI — Product Vision

YuMes ASI (Application Support Intelligence) is an AI-native application support and maintenance workspace that helps teams understand, support, maintain, and continuously improve software applications regardless of their age, complexity, or changes in team membership.

**Every resolved ticket should make the team more capable and the application easier to maintain.**

YuMes is a human-led solution. Its business purpose is to improve team productivity, retain application knowledge, and reduce the cost and risk of maintaining software. Agentic technology is a means to these outcomes, not the product's primary value proposition.

![Traditional Support compared with YuMes ASI: manual investigation and potential knowledge loss versus intelligent collaboration, verified resolution and reviewed, reusable knowledge.](docs/images/agentic/yumes-support-comparison.svg)

The [product definition](README.md#product-definition) establishes the product direction. This vision describes intended experiences and hypotheses, not implemented capabilities, validated commercial claims, or a committed MVP scope.

## The problem

Application support and maintenance teams investigate incidents, fix defects, fulfill service requests, and deliver changes and enhancements across established applications.

- Context is scattered across tickets, source code, documentation, telemetry, and conversations.
- Legacy applications frequently contain undocumented business rules that teams must rediscover from code and other evidence.
- Staff turnover and frequent handovers cause knowledge loss, repeated investigations, and reliance on individual experts.
- Teams struggle to establish why decisions were made, who made them, what has already been tried, and where relevant implementation details live.
- Changes can have unexpected business and technical consequences.
- Closing individual tickets does not necessarily prevent recurring problems or reduce the long-term cost of maintenance.

## Core Product Pillars

| Product pillar | Business value |
| --- | --- |
| Support productivity | Resolve more requests with less effort, reducing time to resolution and cost per ticket. |
| Team intelligence | Coordinate investigations, share findings, and reduce duplicated work and coordination overhead. |
| Application intelligence | Discover undocumented business rules, application behavior, and technical dependencies from evidence, enabling teams to understand and maintain legacy systems. |
| Knowledge continuity | Preserve investigation history and verified solutions across staff changes, reducing dependency on individuals and retaining institutional knowledge. |
| Intelligent handover and faster onboarding | Help new or reassigned engineers resume work without reconstructing context. |
| Decision traceability | Preserve who made a decision, why, when, and the evidence available at the time. |
| Resolution assurance | Assess change impact and effort, verify solutions against request requirements, and reduce rework and maintenance risks. |
| Recurring problem detection | Find related issues and investigate common causes rather than repeatedly addressing symptoms. |
| Support portfolio intelligence | Understand effort and cost drivers across applications. |
| Continuous improvement | Identify technical debt and modernization priorities to improve reliability, maintainability, and long-term maintenance costs. |

These business values are hypotheses to validate, not claims of proven benefits or unique features.

## Operating Model

The ticket is the primary unit of work; the supported application is the primary unit of accumulated application knowledge.

Supported request types include incidents, bug reports, service requests, change requests, and enhancements.

![Two value streams: ticket resolution creates immediate value, while approved application knowledge creates long-term value.](docs/images/agentic/yumes-two-value-streams.svg)

Each support request follows a flexible journey shaped by its complexity and the team's findings. The outcome may include a verified resolution, an approved change, or a recommendation for further action.

### Understand and investigate

Build a clear understanding of each request by connecting information from the application, previous requests, and business documentation. Highlight confirmed findings, uncertainties, and missing information to support informed decisions.

### Collaborate and resolve

Support teams collaborate with AI agents to explore solutions, share findings, and plan resolutions. Team members can delegate approved tasks to agents while retaining control over decisions, external commitments, and sensitive actions.

### Validate and learn

Review the resolution against the request and its acceptance criteria. Capture approved findings, decisions, business rules, and verified solutions to support future investigations and handovers. Keep sources, review status, and dates visible so teams can assess the reliability of the knowledge.

### Knowledge compounds over time

As teams resolve support requests, YuMes turns verified findings, decisions, and solutions into reusable application knowledge. As this knowledge grows, teams can investigate similar issues faster, reduce repeated work, accelerate onboarding, and maintain applications more efficiently.

![Illustrative progression across three tickets: each reviewed resolution contributes knowledge that can be reused in future work.](docs/images/agentic/yumes-knowledge-compounds.svg)

The progression is illustrative. Only reviewed, authorized knowledge is retained for future work.

## Privacy and collaboration

**Private by default, collaborative by design.**

- Personal workspace: private conversations, investigations, drafts, and working notes.
- Shared workspace: artifacts explicitly published for authorized project or application team members.
- Application knowledge: reviewed, attributable information available to authorized people and agents supporting an application.

Sharing should focus on useful artifacts rather than exposing entire conversations. Examples include decisions, findings, proposals, risks, questions, deliverables, investigations, business rules, and verified resolutions.

A user may request publication directly or an agent may propose a draft artifact. The user reviews its content and intended audience before publication. Publication must honor source permissions, confidentiality, and explicit authorization; summaries must not leak restricted information. A manager's role alone does not grant access to personal conversations.

Artifacts should support ownership, provenance, visibility, review status, and revision history. The detailed data model, approval policy, and user experience require separate decisions.

## Target market

The initial market hypothesis is application support and maintenance teams, particularly software services companies, outsourcing companies, managed service providers, and enterprise teams supporting multiple applications.

Potential buyers include support managers, delivery directors, engineering managers, and CTOs. Buyer demand, differentiation, willingness to pay, and pricing require validation.

## Product positioning and boundaries

YuMes is an application support intelligence workspace, not a replacement for existing ticketing systems, repositories, monitoring platforms, or IDEs, and not merely a generic chatbot, coding assistant, knowledge base, or agent builder.

The differentiation hypothesis is a unified, human-led experience combining ticket investigation and resolution, privacy-aware team collaboration, and accumulated application and business knowledge across authorized work systems. This hypothesis requires comparison with existing products and validation with customers.

Integrations should complement current systems of record and execution rather than require teams to migrate all their tools. The product has a bounded commercial purpose with flexible agentic execution inside authorized tasks.

## Success criteria

Establish baselines and evaluate the effect of YuMes on real support and maintenance work using relevant measures:

- Time to resolution, effort and cost per ticket, and tickets resolved per engineer.
- Escalation and reopening rates, resolution quality, and avoidable rework.
- Time to transfer or resume work, time to productive onboarding, and knowledge reuse.
- Accuracy, provenance, freshness, and coverage of application and business knowledge.
- Maintenance cost, recurring issue frequency, and change outcomes.
- Human review burden, user trust, privacy, authorization, and cost of agent execution.

No target improvement is claimed without measurement.

## Product evolution

The first market focus is application support and maintenance. Initial product scope should be defined through customer discovery and evaluation of real ticket workflows, with measurable outcomes and trustworthy controls. Broader use cases are not automatically approved.

Existing project membership, integrations, agent management, tool permissions, playground, and reusable agent runtime are engineering foundations to evaluate and reuse where appropriate. The [SDK](sdk/README.md) remains product-independent.

Detailed MVP scope, ticket synchronization, application ownership and access models, knowledge lifecycle, artifact publication, agent taxonomy, orchestration, pricing, and implementation sequencing require separate decisions. This vision does not authorize a runtime rewrite, data migration, or broad refactor.
