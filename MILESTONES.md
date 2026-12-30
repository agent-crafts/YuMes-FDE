# YuMes ASI — Product Milestones

## Purpose

Build YuMes ASI into a usable application support and maintenance product while developing demonstrated expertise in agentic AI engineering. Each milestone delivers an increment that builds on the previous deployed release and applies the corresponding disciplines of the [Agentic AI Engineering Handbook](learning-hub/handbook/README.md).

The [product vision](YuMes.md) defines the intended business outcomes. The [README](README.md) describes the product and engineering architecture. Milestones connect product value, implementation, deployment and practical mastery.

The ticket is the primary unit of work. The supported application is the primary unit of accumulated knowledge.

## Release plan

| Milestone | Product increment | Proposed release | User outcome | Planning status |
| --- | --- | --- | --- | --- |
| M01 | Agent Management & Playground | `v0.1.0` | Configure and use support agents | Active; implementation recorded |
| M02 | Agent Execution Monitoring | `v0.2.0` | Inspect real agent runs | Next; proposed scope |
| M03 | Personal Support Workspace | `v0.3.0` | Resume private investigations | Active |
| M04 | Intelligent Ticket Investigation | `v0.4.0` | Investigate tickets with evidence | Proposed |
| M05 | Application Knowledge & Reusable Expertise | `v0.5.0` | Reuse reviewed application knowledge | Proposed |
| M06 | Trusted Support Execution | `v0.6.0` | Review quality and approve sensitive actions | Proposed |
| M07 | Virtual Support Team | `v0.7.0` | Coordinate specialist findings | Proposed |
| M08 | Intelligent Support Workflows | `v0.8.0` | Run repeatable support workflows | Proposed |
| M09 | Collaborative Support Workspace | `v0.9.0` | Collaborate, hand over and validate resolutions | Proposed |
| M10 | Continuous Application Improvement | `v1.0.0 candidate` | Improve applications using support history | Proposed |

Release numbers after M01 are provisional planning targets. No dates, deployments, commercial release readiness or mastery are asserted. M01 retains its existing implementation status, and M03 retains its active status. Work can overlap, with deployment increments preserving the earlier usable experience. The remaining scopes and detailed architecture are proposed pending validation and agreement under [AGENTS.md](AGENTS.md).

## Milestone completion

Each milestone has two separately tracked outcomes.

- **Product delivery.** Implement the agreed capabilities, validate the complete user journey and access boundaries, and release a usable increment to an authorized environment. Record the release version, deployment environment and evidence from a post-deployment smoke test or pilot. Deployment requires owner authorization.
- **Engineering mastery.** Understand the concepts, design with explicit trade-offs, implement in YuMes or a representative lab, validate behavior and demonstrate competency through assessment and reproducible evidence. Record theory, implementation, verification and mastery independently in the [learning tracker](learning-hub/handbook/outline.md).

A milestone is complete when both outcomes have verified evidence and agreed acceptance criteria are met. Each release also extends the evaluation suite, execution tracing and durable runtime behavior from the previous release at a level appropriate to its capabilities. Record the evaluation cases, expected results, actual results, configuration identifiers, trace references and recovery test evidence. Reuse earlier regression cases and agree on measurable thresholds incrementally. These are planned requirements; implementation status is recorded separately. Durable runtime means recoverable execution state and safe continuation at explicit boundaries. Execution logs, conversation history and a complete durable workflow address different needs. Deliverable scope, quality thresholds and deployment cadence are agreed incrementally. Security, privacy, human authorization and evaluation apply to every release. Establish usability and outcome baselines early, and measure subsequent releases against them.

## Milestone details

### M01 — Agent Management & Playground

**Business value**

An application support engineer can configure or select a specialist agent and use the Playground to investigate a real support question through authorized integrations.

**Target users** — Support engineers and project administrators.

**Product capabilities**

Establish a reliable foundation for defining, configuring, versioning, testing and executing specialized agents within authorized project boundaries.

This milestone covers the core agent components, runtime, lifecycle management and execution controls. Completion requires validating the component checklist below and addressing essential gaps in draft testing, configuration reproducibility, runtime reliability and dependency security.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Identity | Name, description and discipline | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 02 | Instructions | Purpose, behavior and constraints | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 03 | Model Configuration | Model selection and generation settings | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 04 | Tools | Native tools, MCP tools and capability assignments | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 05 | Versioning | Version creation, publication, activation and reproducibility of instructions and model settings | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 06 | Context | User, project and conversation context | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 07 | Runtime | Model interaction, tool calling and response handling | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 08 | Middleware | Execution interception and extensibility | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 09 | Guardrails | Execution limits, timeouts and cancellation | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 10 | Security & Authorization | Access control, isolation and authorized tool execution | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 11 | Lifecycle Management | Agent creation, configuration, availability and deletion | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 12 | Playground & Testing | Interactive execution, draft testing and behavior validation | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 13 | Execution Reliability | Error handling, failure propagation and predictable execution outcomes | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 14 | Structured Output | Typed response contracts, schema handling and output validation; SDK support exists, product integration requires validation | ![Implemented](https://img.shields.io/badge/Implemented-green) |
| 15 | Dependency Management | Model and tool availability, configuration consistency, credential protection and dependency security | ![Implemented](https://img.shields.io/badge/Implemented-green) |

Versioning covers agent instructions and model settings. Tool assignments remain agent-scoped and are outside this component's versioning acceptance.

**Agentic AI concepts**

Learning discipline — [Agent Foundation](learning-hub/handbook/01-agent-foundation/README.md).

- Agentic AI fundamentals and architecture; agent identities, instructions and models.
- Agent lifecycle, versioning, execution loop, runtime contracts and middleware.
- Native tools, MCP, structured outputs, validation, guardrails, security and execution reliability.

**Acceptance criteria**

Authorized users can define, configure, version, test and reliably execute specialized agents within authorized boundaries. All essential component gaps are resolved, and usability, security and reliability are validated.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Evaluate a configured agent on a small set of representative support questions with expected outcomes, including a successful read-only tool call, missing evidence, denied access and a tool failure. Record task success, tool/argument correctness, response schema validity and unsupported claims through assertions and human review. Keep the fixtures and configuration for reuse.
- **Execution tracing** — Capture a run correlation identifier, agent/version and model identity, model/tool call sequence, elapsed time, outcome and sanitized failure. Use available runtime diagnostics and a development trace for each evaluation case. Do not capture private prompts, secrets or tool payloads by default.
- **Durable runtime** — Keep execution bounded in-process with deadlines, cancellation and explicit terminal outcomes. Test failure and cancellation, and define the restart behavior for interrupted runs. An interrupted run must not be reported as successful or automatically repeat an external side effect. Persisted execution history and automatic resumption are later increments.

**Release & deployment** — Target `v0.1.0`.

An authorized project member can open a deployed Playground, select an enabled agent, read a representative ticket through an approved tool and receive a useful response. Verify project isolation, unavailable dependencies, cancellation and denied tool access.

Deployment evidence — Pending verification.

**Mastery criteria**

Explain agent and runtime boundaries, design and configure a specialist, implement or demonstrate a native/MCP tool with a validated contract, trace execution and diagnose failure. Demonstrate structured response validation, permission enforcement and relevant tests; record theory, lab and assessment evidence separately.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

### M02 — Agent Execution Monitoring

**Business value**

Support engineers and authorized managers can understand what happened during a Playground investigation, including execution failures, tool usage, latency and available cost information.

**Target users** — Support engineers and authorized managers.

**Product capabilities**

Establish reliable visibility into agent executions, their outcomes, resource consumption and operational behavior.

Measure execution cost, reliability, and human review effort in representative ticket investigations. This milestone covers execution records, tracing, usage measurement, cost estimation and authorized operational views. Telemetry must support troubleshooting and accountability without exposing sensitive data or introducing unnecessary execution overhead.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Execution Identity | Unique execution identifier and agent, version, user and project attribution | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 02 | Execution Lifecycle | Track execution start, completion, failure and cancellation | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 03 | Execution History | Persist execution records and expose authorized history | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 04 | Execution Tracing | Correlate model calls, tool invocations and execution events | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 05 | Performance Metrics | Capture execution duration and available operation timings | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 06 | Model Usage | Capture available token usage and model attribution | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 07 | Cost Estimation | Estimate costs from available usage and pricing; distinguish unknown from zero | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 08 | Tool Invocation Tracking | Record tool identity, invocation outcome and timing | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 09 | Failure Diagnostics | Capture sanitized errors, failure categories and cancellation reasons where available | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 10 | Usage Analytics | Present real execution and usage summaries instead of demo data | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 11 | Telemetry Security & Governance | Enforce access boundaries, redaction, retention and sensitive-data protection | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |

**Agentic AI concepts**

Learning discipline — [Execution & Observability](learning-hub/handbook/02-execution-and-observability/README.md).

- Execution lifecycle, correlation IDs and distributed traces.
- Model and tool telemetry, token usage, latency, cost estimation and sanitized diagnostics.
- Operational reliability, telemetry access control and retention.

**Acceptance criteria**

Authorized users can inspect successful, failed and cancelled executions with accurate agent, version, user and project attribution, correlated tool activity, timing and available model usage. Execution history and usage views use real data; cost estimates distinguish unavailable data from zero. Access boundaries, retention and redaction policies are enforced, and sensitive payloads are not recorded by default.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Run the M01 evaluation suite against identified agent versions and repeat representative cases to establish task success, tool reliability, latency, available token usage and estimated cost baselines. Include simulated provider timeouts, tool errors and unavailable usage. Compare results and investigate regressions before release.
- **Execution tracing** — Persist correlated run records and model/tool spans or equivalent events with timing, status, agent/version, authorized user/project attribution and available usage. Demonstrate successful, failed and cancelled runs through the monitoring experience; protect payloads and distinguish missing usage from zero.
- **Durable runtime** — Persist execution lifecycle and terminal outcomes independently of the running process. Detect interrupted or orphaned runs after restart and reconcile them to an explicit recoverable or failed state. Verify that recording failures do not falsely report success and retries do not duplicate side effects. Run history alone does not provide workflow resumption.

**Release & deployment** — Target `v0.2.0`.

Deploy real execution history and monitoring for the M01 experience. A user completes a ticket investigation, finds its attributable run and traces authorized tool steps, including a failed execution. An authorized manager sees operational metrics without gaining access to private payloads.

Deployment evidence — Pending verification.

**Mastery criteria**

Instrument an execution end to end, explain trace and metric boundaries, reproduce a failed tool call and diagnose it from sanitized telemetry. Validate usage accounting, unknown costs, authorization and redaction.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

### M03 — Personal Support Workspace

**Business value**

An engineer can return to an ongoing ticket investigation, resume a private conversation and continue the work across requests and application restarts.

**Target users** — Support engineers.

**Product capabilities**

Enable continuous, resumable interactions with specialized agents through secure, persistent conversations and managed runtime sessions.

This milestone covers server-owned conversation history, session continuity, bounded conversational context and authorized history management. Investigations and drafts are private by default. Ticket association does not confer access to another user's conversations. Conversations preserve the interaction record; sessions manage runtime continuity without requiring a permanently running agent. Persistent conversations do not imply long-term agent memory.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Conversation Management | Create, identify, list and resume persistent conversations | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 02 | Session Lifecycle | Manage runtime session creation, continuity and termination | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 03 | Message History | Persist ordered user and agent messages with server-owned history | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 04 | Multi-turn Interaction | Maintain conversational continuity across agent executions | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 05 | Conversation Context | Assemble bounded conversation history for each execution | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 06 | Agent & Version Continuity | Define agent association and explicit version continuity rules | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 07 | Execution Association | Associate conversation turns with execution records and outcomes | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 08 | Conversation Experience | Provide authorized conversation history, navigation and resume controls | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 09 | Concurrency & Recovery | Prevent conflicting turn updates and handle failed or interrupted turns consistently | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 10 | Ownership & Authorization | Enforce conversation ownership and user, project and agent access boundaries | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 11 | History Lifecycle & Privacy | Define retention, deletion and protection of stored conversation data | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |

**Agentic AI concepts**

Learning discipline — [Conversations & Sessions](learning-hub/handbook/03-conversations-and-sessions/README.md).

- Conversation history, runtime sessions, execution state and multi-turn interaction.
- Agent/version continuity, bounded context, server-side history, concurrency and recovery.
- Conversation ownership, privacy, deletion and retention.

**Acceptance criteria**

Authorized users can create, continue and resume conversations across requests and application restarts without reconstructing history manually. Messages and execution outcomes are consistently associated, agent/version continuity rules and context limits are enforced, and failed or interrupted turns are handled predictably. Conversation ownership, project isolation, retention and deletion policies protect stored information. Users cannot read another user's private investigation solely because they share a ticket, application, project, or manager.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Evaluate multi-turn ticket scenarios for context continuity, factual consistency, agent/version continuity, context limits and isolation. Reuse M01 cases across follow-up turns. Test concurrent requests, interrupted turns, history deletion and unauthorized access to another user's conversation.
- **Execution tracing** — Correlate conversation, turn and runtime execution identifiers; retain ordered turn outcomes, context size and agent/version attribution without exposing private content in shared views. Trace a conversation resumed after restart and diagnose a failed turn from authorized records.
- **Durable runtime** — Persist server-owned conversation history and turn state with stable identifiers and concurrency controls. After restart, resume from the last committed turn and handle interrupted turns explicitly. Test recovery without duplicate messages, tool actions or leaked context. Persisted conversation state does not imply resumption inside an in-flight model call.

**Release & deployment** — Target `v0.3.0`.

Deploy persistent private conversations, history navigation and session continuity on top of existing agents and monitoring. Investigate a ticket over several turns, resume it after restarting the application and verify that another project member cannot access the private conversation.

Deployment evidence — Pending verification.

**Mastery criteria**

Explain conversation versus runtime state; design history and session boundaries, resume an agent run with controlled context, test interrupted/concurrent turns and demonstrate ownership enforcement.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

### M04 — Intelligent Ticket Investigation

**Business value**

An engineer can investigate incidents or defects using ticket details, application code, documentation and operational evidence, receiving attributable findings and explicit uncertainties.

**Target users** — Support engineers.

**Product capabilities**

Enable agents to produce grounded, context-aware responses using relevant and authorized ticket, application, business and operational evidence.

This milestone covers knowledge source access, retrieval, evidence selection and bounded context assembly. Knowledge provides accessible information; context engineering determines which information is supplied to the agent for a particular task. Select ingestion, indexing and retrieval technologies only after validating representative support investigations.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Knowledge Sources | Register approved documents, repositories and external information sources | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 02 | Knowledge Access & Ingestion | Access or ingest supported source content and track processing outcomes | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 03 | Knowledge Organization | Maintain source metadata, document identity and authorized application and project associations | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 04 | Knowledge Indexing | Prepare searchable representations where required by validated use cases | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 05 | Knowledge Retrieval | Retrieve relevant authorized evidence using appropriate search methods | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 06 | Relevance & Ranking | Select and prioritize evidence for the current task | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 07 | Context Assembly | Combine instructions, conversation context, task inputs and retrieved evidence | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 08 | Context Budgeting | Prioritize and bound context within model and execution limits | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 09 | Grounding & Citations | Preserve provenance, cite evidence and expose unsupported claims or evidence gaps | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 10 | Knowledge Freshness & Lifecycle | Track source changes, refresh stale content and remove revoked or deleted material | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 11 | Knowledge Security & Authorization | Enforce source permissions and application and project isolation during access, retrieval and context assembly | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 12 | Retrieval & Context Validation | Measure relevance, grounding and context quality using representative support investigation tasks | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 13 | Ticket & Application Evidence | Assemble authorized request details, related tickets, code, documentation and operational evidence | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |

**Agentic AI concepts**

Learning discipline — [Knowledge & Context Engineering](learning-hub/handbook/04-knowledge-and-context-engineering/README.md).

- Knowledge sources, ingestion and indexing where justified, search, RAG, relevance and ranking.
- Context engineering, context budgets, provenance, grounding and freshness.
- Permission-aware retrieval, evidence quality and retrieval evaluation.

**Acceptance criteria**

A support engineer can investigate a representative application support ticket using authorized sources and receive relevant, source-backed findings with explicit evidence gaps. Context remains within defined limits, source provenance and freshness are visible, and unauthorized or revoked information is excluded. Retrieval and grounding quality are validated against agreed use-case-specific criteria.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Use representative incidents or bugs with known source evidence and withheld information. Evaluate retrieval relevance, citation accuracy, factual grounding, completeness, unsupported hypotheses and permission-aware evidence selection. Compare direct authorized source access and retrieval strategies where applicable.
- **Execution tracing** — Associate each investigation run with its authorized ticket/application, source identifiers and versions when available, retrieval query metadata, selected evidence references, context budget and output references. Trace an answer to its sources while excluding restricted content from telemetry.
- **Durable runtime** — Persist the approved ticket association and reviewable investigation artifacts with provenance. Reopen an interrupted investigation from committed work; re-fetch or revalidate evidence when freshness or access may have changed. Bound retries of transient retrieval failures, and test source deletion, permission revocation and restart without duplicating artifacts.

**Release & deployment** — Target `v0.4.0`.

Deploy a ticket-centered investigation experience for an agreed application and external ticket source. Retrieve authorized context, connect evidence to a source-backed cause hypothesis and generate a reviewable investigation finding. Evaluate representative tickets against the existing manual/Playground baseline.

Deployment evidence — Pending verification.

**Mastery criteria**

Design a retrieval strategy, compare direct source access and indexing where appropriate, implement bounded context assembly and verify citations, revocation and retrieval quality with representative support questions.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

### M05 — Application Knowledge & Reusable Expertise

**Business value**

A team can preserve reviewed application knowledge from a resolved ticket and use it during another investigation, improving continuity across handovers and staff changes.

**Target users** — Support teams.

**Product capabilities**

Preserve reviewed application knowledge across tickets and staff changes, and enable repeatable support practices.

Prioritize reviewed application findings, decisions, business rules, technical dependencies and verified resolutions. Reusable skills guide investigation and resolution. Personal and agent memory, skill formats and storage choices remain design decisions. Private conversations and unreviewed outputs cannot become shared application knowledge by default.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Application Knowledge Model | Associate knowledge with an application, originating ticket, evidence, owner, and review status | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 02 | Knowledge Capture | Draft findings, business rules, decisions and verified solutions from authorized work | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 03 | Review & Publication | Require explicit review and authorization before publishing knowledge for reuse | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 04 | Knowledge Provenance | Track source references, dates, reviewers and revisions | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 05 | Knowledge Retrieval | Make relevant approved knowledge available to authorized users and agents | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 06 | Knowledge Lifecycle | Support correction, supersession, revocation, retention and freshness checks | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 07 | Knowledge Security | Enforce source, application, project and user permissions throughout capture and retrieval | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 08 | Skill Definition & Catalog | Define and maintain reusable procedures, references and expected outcomes | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 09 | Skill Versioning & Assignment | Track revisions and discover and assign eligible skills | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 10 | Skill Activation & Tools | Load relevant instructions and resources within context and tool authorization limits | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 11 | Governed Memory | Evaluate personal, agent and project memory needs, ownership, capture, storage, retrieval, consent and deletion | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 12 | Knowledge & Skill Evaluation | Measure knowledge reuse, grounding, task improvement and unintended behavior | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |

**Agentic AI concepts**

Learning discipline — [Skills & Memory](learning-hub/handbook/05-skills-and-memory/README.md).

- Knowledge capture and lifecycle, application memory and the distinctions among personal, agent and shared memory.
- Skill definition, discovery, activation, versioning and authorized tool use.
- Memory retrieval, provenance, review, consent and permission enforcement.

**Acceptance criteria**

An engineer can reuse a reviewed, attributable finding from an earlier ticket to investigate a related ticket. Authorized team members can review, correct and revoke shared knowledge. Private conversations stay private. Measure reuse and investigation effort against a baseline. Introduce broader memory and skills capabilities when validated needs justify them.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Use paired tickets to measure whether approved knowledge and reusable skills improve accuracy, investigation effort and reuse against a baseline without those capabilities. Assess relevance, stale or contradictory knowledge, review quality, prevention of unauthorized or unreviewed memory retrieval, and skill activation correctness.
- **Execution tracing** — Trace knowledge/skill selection, identifiers and versions, originating tickets, review or publication records, retrieved evidence and resulting outputs. Retain only authorized metadata and references; private conversation content must remain inaccessible to other users.
- **Durable runtime** — Persist knowledge drafts, reviews, publications and revisions as explicit recoverable states. Make publication and applicable indexing/retrieval preparation repeatable without duplicate records, and recover interrupted work safely. Recheck source access on reuse; verify correction, revocation, freshness and deletion after restart.

**Release & deployment** — Target `v0.5.0`.

Deploy reviewed knowledge capture and retrieval for one application. An engineer submits a verified solution or business rule for authorized publication; another authorized engineer reuses it in a related ticket. Verify provenance, correction, revocation and protection of private work. Evaluate a reusable investigation skill where it improves results.

Deployment evidence — Pending verification.

**Mastery criteria**

Design knowledge and memory boundaries, implement review and permission-aware reuse, explain skill activation and demonstrate useful skill or memory retrieval against a simpler baseline. Validate correction, revocation and privacy.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

### M06 — Trusted Support Execution

**Business value**

Engineers and team leads can trust agent-assisted investigations and resolutions using quality evidence, transparent approval decisions and human-controlled actions.

**Target users** — Support engineers and team leads.

**Product capabilities**

Establish measurable support outcome quality, enforceable action policies and explicit human control over sensitive delegated work.

This milestone extends the security and validation foundations from earlier milestones with governed approvals, attributable audit records and systematic evaluations. Start with representative ticket evaluations during the first product slice and expand coverage with each capability. Evaluation evidence supports improvement and release decisions; acceptance thresholds and risk classifications require owner agreement.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Action Policies | Classify actions and enforce permission and risk-based execution rules | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 02 | Human Approval | Request explicit approval for sensitive or destructive actions | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 03 | Approval Lifecycle | Manage approval scope, expiry, rejection and cancellation | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 04 | Auditability | Record attributable policy decisions, approvals and protected action outcomes | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 05 | Security & Adversarial Validation | Test prompt injection, unauthorized actions and data leakage resistance | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 06 | Evaluation Datasets | Maintain representative support tickets, expected outcomes and test cases | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 07 | Evaluation Execution | Run reproducible evaluations against identified agent and capability configurations | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 08 | Quality Metrics | Assess ticket investigation accuracy, grounding, tool correctness, resolution evidence and response quality | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 09 | Operational Evaluation | Assess latency, cost per ticket, reliability and human review burden | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 10 | Regression & Comparative Evaluation | Compare versions and detect behavior regressions against baselines | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 11 | Human Review & Feedback | Capture structured human judgments and failure evidence | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 12 | Acceptance Criteria & Release Gates | Apply owner-approved quality and safety thresholds to release decisions | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |

**Agentic AI concepts**

Learning discipline — [Trust & Evaluation](learning-hub/handbook/06-trust-and-evaluation/README.md).

- Evaluation datasets and metrics, error analysis, agent tuning and regression evaluation.
- Human-in-the-loop oversight, action policies, approval lifecycle and attributable audit records.
- Adversarial validation, prompt injection, safety and release criteria.

**Acceptance criteria**

Sensitive actions cannot execute without required authorization and approvals; approval decisions and action outcomes are attributable and reviewable. Representative evaluations produce reproducible results against identified configurations, expose failure cases and regressions, and assess quality, safety, cost and human review burden against agreed criteria.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Establish versioned, representative evaluation datasets and reusable regression runs. Combine deterministic checks for permissions, tool contracts and expected outcomes with human-reviewed rubrics for grounding and resolution quality; validate any model-based judge against human assessments. Test prompt injection, unauthorized actions, approval rejection/expiry and quality, cost and latency trade-offs. Agree on acceptance thresholds and record failures.
- **Execution tracing** — Correlate each evaluation case and run with agent/model/tool configuration, dataset and rubric versions, trace reference, result, reviewer feedback and policy outcome. For sensitive actions trace the approval reference, scope, decision and authorized action outcome in an attributable audit trail.
- **Durable runtime** — Persist pending approvals and evaluation run progress across restarts. When an approved action resumes, revalidate identity, permissions, scope, expiry and current conditions. Expired or rejected approvals never execute. Checkpoint evaluation batches where needed and prevent duplicate external actions even when outcomes are ambiguous; reconcile or request human review before retrying.

**Release & deployment** — Target `v0.6.0`.

Deploy a review and approval experience for an agreed support action and an evaluation view or reproducible evaluation report for the existing investigation flow. Demonstrate allowed, rejected and unauthorized actions and record quality, safety, cost and human review outcomes.

Deployment evidence — Pending verification.

**Mastery criteria**

Create representative ticket evaluations, run and compare configurations, classify failures and improve a measured weakness. Design and test an approval policy and demonstrate that denied actions cannot execute. Explain quality, latency, cost and risk trade-offs.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

### M07 — Virtual Support Team

**Business value**

An engineer can obtain coordinated input from eligible specialist agents when a support investigation benefits from distinct expertise.

**Target users** — Support engineers.

**Product capabilities**

Enable bounded collaboration between specialized agents when delegation demonstrably improves support outcomes.

Automated delegation is justified through a comparison on representative support tasks. This milestone covers controlled agent invocation, delegation contracts, context sharing, authority propagation and execution lineage. Collaboration must preserve human accountability and shared execution limits. Select coordination patterns based on validated tasks rather than assuming multi-agent execution or a supervisor is always necessary.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Agent Discovery | Identify eligible specialist agents within authorized boundaries | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 02 | Delegation Contracts | Define delegated objectives, inputs, outputs and completion expectations | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 03 | Agent Invocation | Invoke specialist agents through controlled execution interfaces | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 04 | Collaboration Patterns | Support justified coordination patterns without mandatory supervisor agents | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 05 | Authority Propagation | Preserve user, project and tool permissions across delegation | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 06 | Context Sharing | Pass relevant bounded context and evidence between agents | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 07 | Execution Lineage | Correlate parent and child executions and delegated outcomes | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 08 | Delegation Budgets | Enforce shared limits on depth, calls, time and resource consumption | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 09 | Stopping & Failure Handling | Prevent cycles and uncontrolled recursion; propagate failures and cancellation | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 10 | Result Integration | Combine specialist findings with provenance and explicit uncertainties | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 11 | Collaboration Evaluation | Compare delegated outcomes with single-agent and deterministic alternatives | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |

**Agentic AI concepts**

Learning discipline — [Multi-Agent Collaboration](learning-hub/handbook/07-multi-agent-collaboration/README.md).

- Multi-agent fundamentals, delegation contracts, handoffs, shared state and coordination patterns.
- Authority propagation, bounded context, shared budgets, execution lineage and stopping conditions.
- Result integration and comparative multi-agent evaluation.

**Acceptance criteria**

Authorized users can select eligible specialists and review attributable findings. If automated delegation is justified, a representative investigation can be delegated with bounded authority, context and resource consumption; failures, cancellation and stopping conditions are enforced without privilege escalation or uncontrolled recursion. Record comparative evaluation evidence for the decision.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Compare specialist selection and delegated collaboration with single-agent and deterministic baselines using identical support cases and explicit quality, latency, cost and review-effort criteria. Test conflicting findings, child failures, delegation budgets, stopping conditions and privilege escalation. Enable automatic delegation only if the evidence justifies it.
- **Execution tracing** — Correlate parent, child and delegation identifiers, chosen specialists and versions, task/authorization references, timing, budget consumption, outcomes and provenance of integrated results. Trace failure propagation and identify which specialist contributed each finding.
- **Durable runtime** — Where automatic delegation is enabled, persist parent/child task state, bounded delegation inputs or references, committed child results and cancellation state. Simulate a process interruption or child failure; reconcile incomplete tasks, reauthorize resumed work and reuse committed results without uncontrolled repetition or duplicate side effects. Demonstrate these behaviors in a lab even if production delegation remains optional.

**Release & deployment** — Target `v0.7.0`.

Deploy a Virtual Support Team experience with authorized specialists, attributable findings and visible execution lineage. For a representative support case, compare specialist collaboration with a single-agent baseline. Enable automated delegation where the comparison justifies it, and retain a usable specialist-selection experience otherwise.

Deployment evidence — Pending verification.

**Mastery criteria**

Design and demonstrate bounded delegation in a controlled lab and compare coordination patterns with simpler execution. Prove permission propagation, failure/cancellation behavior and stopping conditions; document whether production delegation is justified.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

### M08 — Intelligent Support Workflows

**Business value**

An engineer can follow and monitor an agreed repeatable support workflow from investigation to review, with reliable progress and controlled recovery.

**Target users** — Support engineers and leads.

**Product capabilities**

Enable longer-running, bounded support work through durable missions, coordinated tasks and reviewable deliverables.

Durable orchestration is justified by the support workflow requirements. This milestone covers mission objectives, task dependencies, workflow coordination, persistent execution state and human checkpoints. Prefer deterministic orchestration where sufficient; introduce autonomous coordination only when justified by validated use cases. Workflow architecture and execution semantics require agreement before implementation.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Mission Definition | Define objectives, constraints, expected deliverables and completion criteria | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 02 | Task Management | Define tasks, dependencies, ownership and progress | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 03 | Workflow Definition | Describe execution steps, transitions and decision rules | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 04 | Orchestration | Coordinate agent, tool and human tasks using justified execution patterns | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 05 | Durable Execution State | Persist mission and task state across interruptions | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 06 | Scheduling & Dispatch | Dispatch eligible work according to dependencies and execution limits | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 07 | Human Checkpoints | Pause for review, decisions and required approvals | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 08 | Progress & Visibility | Expose mission status, task outcomes and execution lineage | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 09 | Recovery & Retry | Resume interrupted work with bounded retries and duplicate-action safeguards | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 10 | Cancellation & Termination | Stop missions and propagate cancellation to active work | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 11 | Deliverable Management | Associate outputs, evidence and completion results with missions | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 12 | Workflow Validation | Verify state transitions, recovery, authorization and end-to-end outcomes | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |

**Agentic AI concepts**

Learning discipline — [Missions & Workflows](learning-hub/handbook/08-missions-and-workflows/README.md).

- Workflow definitions, task dependencies, deterministic and agentic orchestration.
- Durable execution, state transitions, scheduling, retries, idempotency and recovery.
- Human checkpoints, progress visibility, cancellation and workflow evaluation.

**Acceptance criteria**

An agreed support workflow can be executed and reviewed with visible progress, attributable deliverables, and required approvals. For at least one bounded support workflow, interruptions, resumption, cancellation, recovery and retries must be verified without unintended duplicate actions. Assess completion against agreed objectives.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Test an end-to-end support workflow against known completion criteria, including interruption at each critical checkpoint, failure injection, retries, rejected approvals, cancellation and duplicate-action prevention. Compare a deterministic orchestration baseline with agentic decisions where applicable; assess completion quality, recovery, time, cost and human effort.
- **Execution tracing** — Record a workflow/mission identifier, task and attempt identifiers, state transitions, dependencies, checkpoints, approvals, execution traces and attributable deliverables. Use the trace to reconstruct an interrupted workflow and explain recovery decisions without exposing sensitive payloads.
- **Durable runtime** — Deploy one bounded durable support workflow with persisted task state, explicit checkpoints and human waits. Recover after process restart from the last committed state, recheck authorization, apply bounded retries and use idempotency or reconciliation for external effects. Verify duplicate dispatch, ambiguous outcomes, cancellation and recovery. The implementation can be deterministic, and storage and orchestration technology remain design decisions.

**Release & deployment** — Target `v0.8.0`.

Deploy a repeatable workflow for an agreed support request, such as incident investigation or change assessment, using authorized tools and human checkpoints. Demonstrate progress, review and completion. Demonstrate durable execution and recovery for the selected workflow; introduce autonomous orchestration only if justified. Verify cancellation, recovery and duplicate-action safeguards.

Deployment evidence — Pending verification.

**Mastery criteria**

Model the workflow as explicit state and transitions, implement and demonstrate durable recovery and idempotent actions, test failures and human checkpoints, and defend orchestration trade-offs using measured support outcomes.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

### M09 — Collaborative Support Workspace

**Business value**

A support team can coordinate investigation, resolution and handover around a shared ticket and application while preserving individual conversations.

**Target users** — Application support teams.

**Product capabilities**

Enable support engineers to investigate a ticket with authorized context, collaborate on reviewed artifacts, and validate a resolution in a practical daily workspace.

Build on the ticket investigation capabilities from M04 and reviewed application knowledge from M05. Integrate the previous releases into a collaborative workspace for resolution, handover and team coordination. The external ticketing system remains the system of record unless an ownership decision explicitly changes that boundary. Application-to-project mapping, ticket synchronization and sharing rules require agreement before implementation.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Application & Ticket Context | Associate a supported application and external ticket with authorized work context | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 02 | Ticket Investigation | Clarify the request, gather evidence, assess possible causes and surface uncertainties | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 03 | Private Workspace | Resume private conversations, investigations and drafts within the authorized ticket context | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 04 | External Work Integrations | Connect approved ticketing, repositories, documentation and operational evidence | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 05 | Findings & Decision Records | Capture attributable evidence, decisions, rationale, risks and open questions | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 06 | Shared Artifacts | Publish selected reviewed findings and deliverables to authorized audiences | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 07 | Team Coordination & Handover | Share approved progress and transfer investigation context across team members | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 08 | Resolution Planning | Assess impact, propose changes and identify validation requirements | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 09 | Resolution Assurance | Review resolution evidence against request requirements and acceptance criteria | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 10 | Knowledge Contribution | Submit approved findings and verified resolutions for application knowledge reuse | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 11 | Team Governance & Isolation | Enforce visibility, source access, privacy and application and project boundaries | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 12 | Support Outcome Evaluation | Compare investigation time, resolution quality, rework and human effort with baselines | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |

**Agentic AI concepts**

Learning discipline — [Forward Deployed Engineering](learning-hub/handbook/09-forward-deployed-engineering/README.md).

- Agentic SDLC, enterprise work integration, identity and authorization boundaries.
- Human-agent collaboration, reviewed artifacts, decision traceability, handover and resolution assurance.
- Integrated YuMes capstone: architecture, deployment, operational and outcome evaluation.

**Acceptance criteria**

An authorized engineer investigates a representative ticket from an existing system and produces a source-backed finding or resolution proposal. Another authorized team member can resume work using explicitly shared artifacts without gaining access to private conversations. Resolution evidence and approved knowledge contributions are traceable to the ticket. Validate improvement against an agreed support baseline.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Evaluate shared ticket journeys with multiple support engineers, including handover quality, resolution assurance, decision traceability, knowledge contribution, rework, access isolation and leakage from private conversations. Compare completion and handover effort with earlier releases; verify review and publication policies across users.
- **Execution tracing** — Connect authorized ticket/application context, reviewed artifacts, decision revisions, handover events, approval references and associated run/workflow traces. Demonstrate that an authorized team member can understand shared progress while private execution details remain restricted.
- **Durable runtime** — Carry durable workflow and artifact state into collaborative work. Persist review and handover checkpoints, protect against concurrent edits and duplicate publication, and revalidate ownership and permissions when another authorized user resumes shared work. Test restart and ownership changes without exposing private state.

**Release & deployment** — Target `v0.9.0`.

Deploy a team workspace consolidating prior releases. One engineer investigates a ticket and explicitly publishes reviewed findings and a decision; a second engineer resumes it, checks resolution evidence and contributes verified application knowledge. Test cross-user and cross-application isolation. Pilot with an agreed support team.

Deployment evidence — Pending verification.

**Mastery criteria**

Design and present the integrated architecture, implement and verify an end-to-end case across multiple authorized users, evaluate handover and resolution quality, and complete the relevant capstone and assessment with evidence. Preserve external systems of record.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

### M10 — Continuous Application Improvement

**Business value**

Support managers and teams can identify recurring issues, cost drivers and maintenance opportunities from reviewed support history, and use those insights to improve applications.

**Target users** — Support managers and engineering leads.

**Product capabilities**

Use reviewed support history and application knowledge to identify recurring problems and opportunities to reduce maintenance cost and risk.

Develop this milestone after establishing trustworthy ticket outcomes and application knowledge. Portfolio and trend insights depend on representative, authorized data, reliable metrics and validated customer needs.

#### Engineering capability checklist

| # | Component | Responsibility | Status |
| --- | --- | --- | --- |
| 01 | Related & Recurring Issues | Identify related tickets and evidence of recurring issues | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 02 | Problem Analysis | Investigate potential shared causes and distinguish hypotheses from confirmed findings | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 03 | Application Intelligence | Reveal reviewed business rules, application behavior and dependencies | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 04 | Support Portfolio Insights | Compare effort, cost and quality trends across authorized applications | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 05 | Improvement Opportunities | Identify reliability, maintainability, technical debt and modernization candidates | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |
| 06 | Improvement Evaluation | Track approved actions and compare outcomes with historical baselines | ![Planned](https://img.shields.io/badge/Planned-lightgrey) |

**Agentic AI concepts**

Learning discipline — [Integrated capstone and final assessment](learning-hub/handbook/09-forward-deployed-engineering/README.md).

- Production agentic application evaluation across the nine handbook disciplines.
- Longitudinal knowledge reuse, support portfolio intelligence, recurring issue analysis and outcome measurement.
- Operational maturity, reliability, security, cost management and continuous improvement.

**Acceptance criteria**

Support managers and engineers can review evidence-backed recurring issues or improvement opportunities, trace each recommendation to authorized sources, and assess results against agreed baselines. Insights respect application and project access boundaries.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Run an integrated regression and representative pilot suite covering earlier releases and recurring-issue or improvement recommendations. Evaluate accuracy, false associations, source provenance, security, reliability, latency, cost per ticket, handover time and verified knowledge reuse against agreed baselines. Review long-term outcome changes and residual risks rather than assuming commercial value.
- **Execution tracing** — Link authorized portfolio insights to application/ticket evidence and associated execution, workflow, evaluation and review records. Monitor operational reliability, recovery rate, failed runs and available costs; verify retention, redaction, access control and the ability to investigate incidents using traces.
- **Durable runtime** — Validate production recovery of the integrated runtime, including persisted workflows, approvals, delegated work where enabled and knowledge processing. Checkpoint long-running insight computation where needed. Exercise controlled restart, backup/restore and interrupted external actions; reconcile ambiguous effects, prevent duplicate work, and record recovery targets and observed results.

**Release & deployment** — Target `v1.0.0 candidate`.

Target an integrated product release candidate after earlier milestones. Deploy evidence-backed application and portfolio insights over authorized representative data. Pilot recurring issue analysis and an improvement recommendation, assess outcomes against baselines, and review operational readiness, security, supportability and limitations before commercial release.

Deployment evidence — Pending verification.

**Mastery criteria**

Demonstrate a complete, attributable support journey and production trade-off review. Measure outcome changes on representative work, diagnose remaining weaknesses, present technical decisions and complete the final assessment and retrospective. Mastery requires demonstrated competence across disciplines, not release completion alone.

Mastery evidence — Tracked separately in the handbook. No completion is assumed here.

## Product outcome and engineering mastery

By the final milestone, the intended product experience covers investigation, resolution, collaboration, knowledge continuity and continuous improvement. Evaluate customer value against agreed baselines for resolution time, cost per ticket, throughput, reopened tickets, handover and onboarding time, verified knowledge reuse, recurring issue frequency and maintenance cost. Validate access isolation and disclosure risk throughout.

The engineering objective is mastery of all nine Agentic AI Engineering Handbook disciplines, demonstrated with practical work, reproducible validation, assessments and an integrated capstone. Product release and mastery evidence remain separately reviewable.

Adjust implementation details and sequencing when pilot evidence warrants it. Preserve the reusable SDK's independence and complement existing systems of record.
