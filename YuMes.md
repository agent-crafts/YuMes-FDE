# YuMes ASI — Product Vision

YuMes ASI (Application Support Intelligence) is an AI-native application support and maintenance workspace that helps teams understand, support, maintain, and continuously improve software applications regardless of their age, complexity, or changes in team membership.

**Every resolved ticket should make the team more capable and the application easier to maintain.**

YuMes is a human-led solution. Its business purpose is to improve team productivity, retain application knowledge, and reduce the cost and risk of maintaining software. Agentic technology is a means to these outcomes, not the product's primary value proposition.

The [product definition](README.md#product-definition) establishes the product direction. This vision describes intended experiences and hypotheses, not implemented capabilities, validated commercial claims, or a committed MVP scope.

## The problem

Application support and maintenance teams investigate incidents, fix defects, fulfill service requests, and deliver changes and enhancements across established applications.

- Context is scattered across tickets, source code, documentation, telemetry, and conversations.
- Legacy applications frequently contain undocumented business rules that teams must rediscover from code and other evidence.
- Staff turnover and frequent handovers cause knowledge loss, repeated investigations, and reliance on individual experts.
- Teams struggle to establish why decisions were made, who made them, what has already been tried, and where relevant implementation details live.
- Changes can have unexpected business and technical consequences.
- Closing individual tickets does not necessarily prevent recurring problems or reduce the long-term cost of maintenance.

## Target market

The initial market hypothesis is application support and maintenance teams, particularly software services companies, outsourcing companies, managed service providers, and enterprise teams supporting multiple applications.

Potential buyers include support managers, delivery directors, engineering managers, and CTOs. Buyer demand, differentiation, willingness to pay, and pricing require validation.

## Core product pillars

| Pillar | Intended business value |
| --- | --- |
| Support productivity | Resolve more requests with less effort and improve time to resolution. |
| Team intelligence | Coordinate investigations, share findings, and reduce duplicated work. |
| Application intelligence | Build an evidence-backed understanding of code, architecture, dependencies, and business rules. |
| Knowledge continuity | Preserve decisions, investigation history, verified solutions, and handover context across staff changes. |
| Resolution assurance | Improve resolution quality, identify change risks, and make verification evidence accessible. |
| Continuous improvement | Identify recurring problems, technical debt, modernization priorities, and opportunities to reduce maintenance costs. |

## Commercial value hypotheses

| Value proposition | Intended outcome |
| --- | --- |
| Faster resolution and lower support cost | Reduce time and effort per request. |
| Team collaboration | Reduce duplicated investigations and coordination overhead. |
| Knowledge retention and business continuity | Reduce dependency on individuals and preserve institutional knowledge. |
| Intelligent handover and faster onboarding | Help new or reassigned engineers resume work without reconstructing context. |
| Application intelligence and business discovery | Recover application behavior, business rules, and dependencies from available evidence, even when documentation is incomplete. |
| Decision traceability | Preserve who made a decision, why, when, and the evidence available at the time. |
| Change impact analysis and estimation | Understand potentially affected behavior and estimate work with relevant historical context. |
| Recurring problem detection | Find related issues and investigate common causes rather than repeatedly addressing symptoms. |
| Resolution quality | Verify proposed fixes against request requirements and reduce avoidable rework. |
| Technical debt and modernization intelligence | Identify improvements that could reduce maintenance effort and risk. |
| Support portfolio intelligence | Understand effort and cost drivers across applications. |
| Continuous application improvement | Turn individual support outcomes into opportunities to improve maintainability and reliability. |

These propositions are hypotheses to validate, not claims of proven benefits or unique features.

## Target work model

The ticket is the primary unit of work; the supported application is the primary unit of accumulated application knowledge.

Supported request types include incidents, bug reports, service requests, change requests, and enhancements.

```mermaid
flowchart TB
    T["Incoming ticket<br/>Incident · Bug · Service request · Change · Enhancement"]
    S["Authorized sources<br/>Code · Documentation · Tickets · Telemetry"]
    K[("Application knowledge<br/>Business rules · Decisions · Verified solutions")]

    subgraph WORK["YuMes ASI — Ticket workspace"]
        direction LR
        A["Understand<br/>& investigate"]
        B["Collaborate<br/>& resolve"]
        C["Validate<br/>the outcome"]
        A --> B --> C
    end

    T --> WORK
    S --> WORK
    K -->|Reuse approved knowledge| WORK
    WORK --> O["Resolution outcome"]
    WORK --> P["Review & publish<br/>Findings · Evidence · Handover context"]
    P -->|Authorized, approved artifacts only| K

    classDef input fill:#F1F5F9,stroke:#94A3B8,color:#243447
    classDef stage fill:#E8F2EA,stroke:#55906A,color:#173D2A,stroke-width:1.5px
    classDef outcome fill:#E4F3EA,stroke:#36805B,color:#173D2A,stroke-width:1.5px
    classDef review fill:#FFF7E6,stroke:#C28A34,color:#583B14
    classDef knowledge fill:#173D2A,stroke:#173D2A,color:#FFFFFF,stroke-width:2px

    class T,S input
    class A,B,C stage
    class O outcome
    class P review
    class K knowledge
    style WORK fill:#F8FAFC,stroke:#94A3B8,stroke-width:1px,color:#243447
```

The lifecycle is illustrative, not a mandatory orchestration sequence. Work can loop, be handed over, or end with an explanation, a recommendation, an approved change, or an evidence-backed conclusion.

### Understand and investigate

Use authorized sources to understand the request, recover relevant context, inspect related tickets, code, documentation, telemetry, and applicable business rules. Distinguish verified observations, hypotheses, uncertainty, and missing evidence. Do not assume that historical decisions or inferred rules are correct.

### Collaborate and resolve

Support staff work independently or together with agents, compare options, share useful findings, prepare resolution plans, and delegate bounded authorized work. Humans retain responsibility for decisions, external commitments, and sensitive actions.

### Validate and learn

Review resolution evidence against the request and applicable acceptance criteria. Capture approved findings, decisions, verified solutions, relevant business rules, and handover context so future work starts with better information. Keep source attribution, application scope, review state, and freshness visible; do not treat unverified outputs as authoritative knowledge.

## Privacy and collaboration

**Private by default, collaborative by design.**

- Personal workspace: private conversations, investigations, drafts, and working notes.
- Shared workspace: artifacts explicitly published for authorized project or application team members.
- Application knowledge: reviewed, attributable information available to authorized people and agents supporting an application.

Sharing should focus on useful artifacts rather than exposing entire conversations. Examples include decisions, findings, proposals, risks, questions, deliverables, investigations, business rules, and verified resolutions.

A user may request publication directly or an agent may propose a draft artifact. The user reviews its content and intended audience before publication. Publication must honor source permissions, confidentiality, and explicit authorization; summaries must not leak restricted information. A manager's role alone does not grant access to personal conversations.

Artifacts should support ownership, provenance, visibility, review status, and revision history. The detailed data model, approval policy, and user experience require separate decisions.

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
