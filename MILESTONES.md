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

A milestone is complete when both outcomes meet the agreed acceptance criteria and have verified evidence.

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

- **Project administrators** — Configure, version, test and enable specialist agents and their authorized tools, so the team has reliable, reusable support assistants.
- **Support engineers** — Select an enabled agent in the Playground, investigate a representative ticket through an approved tool and receive a useful response.
- **Project administrators and support engineers** — Verify that agents execute only within authorized project and tool boundaries, including denied access, unavailable dependencies and cancellation.
- **Release reviewers** — Confirm essential component gaps are resolved and usability, security and reliability meet agreed criteria.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Test task success, tool calls and arguments, structured output, grounding, denied access and tool failures. Save reusable test cases.
- **Execution tracing** — Record run ID, agent/version, model, tool activity, duration, outcome and sanitized errors. Exclude sensitive payloads.
- **Durable runtime** — Enforce deadlines, cancellation and explicit run outcomes. Handle interruptions safely without claiming success or repeating external actions.

**Release & deployment** — Target `v0.1.0`.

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

- **Support engineers** — Inspect their authorized execution history and identify why a run succeeded, failed or was cancelled, reducing troubleshooting effort.
- **Authorized managers** — Review real execution and usage summaries with timing, available token usage and estimated cost to understand support effort. Unknown costs remain distinct from zero.
- **Authorized operators** — Trace model and tool activity to the relevant agent, version, user and project without exposing restricted payloads.
- **Release reviewers** — Verify accurate run attribution, access control, retention and redaction.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Run regression tests across agent versions. Measure task success, tool reliability, latency, token usage and estimated cost.
- **Execution tracing** — Persist correlated run, model and tool events with timing, status, attribution and available usage.
- **Durable runtime** — Persist run lifecycle and outcomes. Reconcile interrupted runs after restart and prevent duplicate side effects.

**Release & deployment** — Target `v0.2.0`.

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

- **Support engineers** — Create, continue and resume private investigations across requests and restarts without reconstructing ticket context manually.
- **Support engineers** — Review their conversation and execution history, continue from the last committed turn and recover predictably from interrupted turns.
- **Conversation owners** — Manage their history under agreed retention and deletion policies.
- **Release reviewers** — Verify context limits, agent/version continuity, concurrent turn handling and privacy across users, tickets, applications and projects.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Test multi-turn context, consistency, version continuity, concurrency, interrupted turns and conversation isolation.
- **Execution tracing** — Correlate conversation, turn and run IDs. Trace context size, agent version and turn outcomes without exposing private content.
- **Durable runtime** — Persist conversation history and turn state. Resume from the last committed turn without duplicate messages or actions.

**Release & deployment** — Target `v0.3.0`.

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

- **Support engineers** — Open a representative application support ticket and investigate it using authorized ticket details, code, documentation and operational evidence.
- **Support engineers** — Receive relevant findings with source references, possible causes, missing information and explicit uncertainties, enabling informed next steps.
- **Support engineers** — Inspect source provenance and freshness, and verify a finding against accessible evidence.
- **Release reviewers** — Measure retrieval relevance and grounding against agreed cases, enforce context limits and exclude revoked or unauthorized evidence.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Measure retrieval relevance, citation accuracy, factual grounding, evidence gaps and authorized source selection on representative tickets.
- **Execution tracing** — Link investigations to ticket/application, source versions, retrieval, selected evidence, context budget and output references.
- **Durable runtime** — Recover committed investigation artifacts. Revalidate source access and freshness, bound retries and prevent duplicate artifacts.

**Release & deployment** — Target `v0.4.0`.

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

- **Support engineers** — Reuse approved, attributable findings, business rules and verified solutions from earlier tickets to reduce repeated investigation.
- **Authorized knowledge contributors and reviewers** — Submit, review, publish, correct and revoke application knowledge while preserving evidence and review history.
- **Support teams** — Benefit from shared application knowledge without receiving access to private conversations or restricted sources.
- **Release reviewers** — Measure knowledge reuse and investigation effort against a baseline. Introduce broader memory and skills where their value is demonstrated.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Compare ticket outcomes with and without approved knowledge and skills. Test relevance, activation, freshness and unauthorized retrieval.
- **Execution tracing** — Trace knowledge and skill selection, versions, source tickets, review decisions and resulting outputs.
- **Durable runtime** — Persist drafts, reviews, publications and revisions. Recover interrupted processing without duplicate records and enforce revocation on reuse.

**Release & deployment** — Target `v0.5.0`.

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

- **Support engineers** — Review agent findings and resolution evidence, and request approval for a sensitive support action.
- **Authorized approvers** — Review the proposed action, evidence and scope, then approve or reject it before execution. Decisions and outcomes remain attributable.
- **Support leads** — Review reproducible evaluation results and understand quality, safety, cost, regressions and human review effort.
- **Release reviewers** — Verify agreed quality criteria and demonstrate that denied, expired or unauthorized actions cannot execute.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Run versioned quality and safety evaluations with deterministic checks and validated human/model judgments. Test prompt injection, approval policies and regressions.
- **Execution tracing** — Correlate evaluation cases, configurations, trace references, results and approval decisions in an attributable audit trail.
- **Durable runtime** — Persist pending approvals and evaluation progress. Reauthorize resumed actions, enforce expiry and reconcile ambiguous effects before retrying.

**Release & deployment** — Target `v0.6.0`.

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

- **Support engineers** — Select authorized specialist agents to investigate different aspects of a support request and review their attributable findings.
- **Support engineers** — Use coordinated specialist results where automated delegation demonstrates value, with clear evidence, uncertainties and execution boundaries.
- **Support leads** — Compare specialist collaboration with single-agent and deterministic approaches to assess quality, cost and effort.
- **Release reviewers** — Verify bounded authority, context and resource usage, cancellation and failure handling without privilege escalation or uncontrolled recursion. Enable automated delegation only where justified.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Compare specialist collaboration with single-agent and deterministic baselines. Test delegation failures, budgets, stopping conditions and permission propagation.
- **Execution tracing** — Correlate parent/child runs, delegation, specialists, budgets, outcomes and finding provenance.
- **Durable runtime** — Where delegation is enabled, recover persisted tasks and committed results with reauthorization and duplicate-action protection. Verify in a lab.

**Release & deployment** — Target `v0.7.0`.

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

- **Support engineers** — Start an agreed support workflow, follow its progress and review attributable deliverables through completion.
- **Support engineers and authorized approvers** — Review human checkpoints and approve sensitive actions within their roles.
- **Support leads** — Assess workflow completion, quality and effort against the agreed objectives.
- **Authorized operators** — Recover a bounded workflow after interruption, resume or cancel it, and verify retries do not repeat external actions unintentionally.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Evaluate end-to-end completion, checkpoint failures, recovery, cancellation, approvals, cost and human effort. Compare deterministic and agentic orchestration.
- **Execution tracing** — Trace workflow and task IDs, attempts, state transitions, checkpoints, approvals and deliverables.
- **Durable runtime** — Deploy one durable workflow with persistent state, human waits, restart recovery, bounded retries and idempotency or reconciliation.

**Release & deployment** — Target `v0.8.0`.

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

- **Support engineers** — Investigate a ticket from an existing system and produce a source-backed finding or resolution proposal.
- **Authorized team members** — Share reviewed artifacts and resume work during handover without reconstructing investigation context or gaining access to private conversations.
- **Support leads and authorized reviewers** — Review attributable decisions, resolution evidence and approved knowledge contributions linked to the ticket.
- **Release reviewers** — Measure handover and resolution outcomes against an agreed support baseline and verify privacy, team permissions and source access.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Evaluate team handover, resolution quality, rework, knowledge contribution and cross-user privacy against earlier releases.
- **Execution tracing** — Link authorized ticket context, shared artifacts, decisions, handovers, approvals and run/workflow traces. Restrict private details.
- **Durable runtime** — Persist review and handover checkpoints. Verify restart, concurrent edits, reauthorization and duplicate-publication protection.

**Release & deployment** — Target `v0.9.0`.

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

- **Support managers** — Review evidence-backed recurring issues, effort and cost drivers across authorized applications to prioritize support improvements.
- **Engineering leads** — Inspect maintainability, reliability and technical debt opportunities with attributable evidence to inform improvement decisions.
- **Support engineers** — Use related ticket findings and verified application knowledge to investigate recurring problems and propose preventive actions.
- **Support managers and release reviewers** — Compare improvement outcomes with agreed baselines, trace recommendations to authorized sources and verify application and project access boundaries.

**Evaluation, tracing & durable runtime**

- **Agent evaluation** — Run integrated regression and pilot evaluations for accuracy, recurring issue detection, security, reliability, cost and knowledge reuse against agreed baselines.
- **Execution tracing** — Correlate portfolio insights with authorized evidence and execution, workflow, evaluation and review records. Monitor reliability, recovery and costs.
- **Durable runtime** — Validate integrated production recovery, checkpoint long-running work as needed, test backup/restore and reconcile interrupted external effects.

**Release & deployment** — Target `v1.0.0 candidate`.

## Product outcome and engineering mastery

By the final milestone, the intended product experience covers investigation, resolution, collaboration, knowledge continuity and continuous improvement. Evaluate customer value against agreed baselines for resolution time, cost per ticket, throughput, reopened tickets, handover and onboarding time, verified knowledge reuse, recurring issue frequency and maintenance cost. Validate access isolation and disclosure risk throughout.

The engineering objective is mastery of all nine Agentic AI Engineering Handbook disciplines, demonstrated with practical work, reproducible validation, assessments and an integrated capstone. Product release and mastery evidence remain separately reviewable.

Adjust implementation details and sequencing when pilot evidence warrants it. Preserve the reusable SDK's independence and complement existing systems of record.
