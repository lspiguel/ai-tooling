# AI Tooling

A practical playbook for AI-augmented implementation and maintenance of Microsoft Dynamics 365 Customer Engagement and the broader Power Platform: curated workflows, prompts, tooling, and skills organized around a delivery loop. The goal is to help development teams achieve greater productivity and higher quality during implementation of software projects.

---

## The core idea: context is the grounding

In consulting, project and development work the **main issue for AI tooling is how to provide it with context**. AI is not useful if it is not aware of things like:

- Phase within a plan (are we planning and no work has been done yet? are we in maintenance mode and we have a multi-year user base? somewhere in the middle?)
- What's already built (are there components already in place? what columns does this table have? artifacts already built)
- Overall design (which can be at the Enterprise level, module level, and specific design patterns to be used)
- Plans in place (epics, features, user stories, documentation that describes from a functional perspective what has been done, what's planned to be built and when)
- Existing constraints (which tools can be used, security restrictions, licensing, budget, capacity; is there a code freeze?)
- Tools (including development, design, project management and other tools)

This **context** is the grounding that an AI needs to provide answers and build artifacts that work. Building or standardizing the grounding once is most of the leverage — everything below depends on it.

---

## How work is organized

Project work moves through a **grounding layer**, two **one-time setups** (initial per-person/per-team, then per-client/per-engagement), and an iterative **delivery loop** of six activities. Each activity is executed through two tool surfaces — **general-purpose AI assistants** (Claude.ai, ChatGPT, M365 Copilot) and **coding assistants & agentic environments** (GitHub Copilot, Claude Code, Cursor) — because the surface, not the model, determines what the AI can see and act on.

The grounding layer resides in **git repositories**: a `<client>-Context/` repository holding markdown snapshots of the Dataverse environment (entities, security model, solutions — produced with the [D365 Context Exporter](tooling/D365ContextExporter/README.md)) alongside per-story folders and engagement documents, and for the coding-assistant surface also `<client>-d365/` (unpacked solutions & source code) and `<client>-wiki/` (live documentation). General-purpose assistants receive these as uploaded context packs ([A.1](workflows/1-general-purpose-assistants/a.1-grounding.md)); coding assistants read the repositories directly ([A.3](workflows/3-coding-assistants/a.3-grounding.md)), complemented by live skill, MCP and tool access.

The full playbook is the **[Activity × Tooling Matrix](workflows/ai-augmented-d365ce-activity-matrix.md)** (also as a [visual infographic](workflows/matrix-infographic.html)). Each cell links to a per-activity guide:

| Activity | General-Purpose Assistants | Coding Assistants & Agents |
|---|---|---|
| **[A] Grounding Layer** | [A.1](workflows/1-general-purpose-assistants/a.1-grounding.md) — Context git repository + [D365 Context Exporter XrmToolBox](tooling/D365ContextExporter/README.md) | [A.3](workflows/3-coding-assistants/a.3-grounding.md) — Context, Solutions/Code, Wiki git repositories |
| **[B] Initial one-time setup** | [B.1](workflows/1-general-purpose-assistants/b.1-initial-setup.md) | [B.3](workflows/3-coding-assistants/b.3-initial-setup.md) |
| **[C] Project setup** | [C.1](workflows/1-general-purpose-assistants/c.1-project-setup.md) | [C.3](workflows/3-coding-assistants/c.3-project-setup.md) |
| **[1] Specification / Intent** | [1.1](workflows/1-general-purpose-assistants/1.1-specification.md) | [1.3](workflows/3-coding-assistants/1.3-specification.md) |
| **[2] Planning / Design** | [2.1](workflows/1-general-purpose-assistants/2.1-planning.md) | [2.3](workflows/3-coding-assistants/2.3-planning.md) |
| **[3] Tasking** | [3.1](workflows/1-general-purpose-assistants/3.1-tasking.md) | [3.3](workflows/3-coding-assistants/3.3-tasking.md) |
| **[4] Implementation / Build** | [4.1](workflows/1-general-purpose-assistants/4.1-implementation.md) | [4.3](workflows/3-coding-assistants/4.3-implementation.md) |
| **[5] Validation / Peer review / Close out** | [5.1](workflows/1-general-purpose-assistants/5.1-validation-peer-review.md) | [5.3](workflows/3-coding-assistants/5.3-validation-peer-review.md) |
| **[6] Documentation / Information sharing** | [6.1](workflows/1-general-purpose-assistants/6.1-documentation.md) | [6.3](workflows/3-coding-assistants/6.3-documentation.md) |

**Ground rule — human-in-the-loop at every decision point.** AI drafts; a person decides. Every workflow above assumes review gates, not autopilot. Client data handling, assistant-tier selection, and licensing considerations are covered in the matrix's [Considerations](workflows/ai-augmented-d365ce-activity-matrix.md#considerations) section.

---

## Spotlight: Agent Companion MCP

**[D365 Agent Companion MCP](tooling/D365AgentCompanionMcp/README.md)** is an XrmToolBox plugin, available in the XrmToolBox Tool Library, that gives a local coding agent live, person-approved access to a Dataverse environment over the Model Context Protocol.

**The gap it closes.** A coding agent can read and edit everything already in a solution export. It cannot see what is not in one yet — an out-of-box form nobody has customized, the view a story has to change, a table's ribbon — and PAC CLI can neither create an empty solution nor add a table without all its subcomponents.

| It gives the agent | It keeps with a person |
|---|---|
| Discovery: connections, publishers, solutions and their components, tables, relationships, choices, forms, views, classic ribbons, FetchXML over configuration tables, and component state for the overwrite check | Approving **every call**, in the plugin tab bound to that environment, with the agent's stated reason beside the arguments |
| Solution shaping: empty unmanaged work-in-progress (WIP) solutions, and existing components added **without required components or subcomponents** — then read back | Confirming which connection is development; Write calls refuse anywhere else |
| A visible log of every call and its outcome, per environment | Publisher creation (off by default), deletions, pipeline runs, commits and pushes |

**How it is used.** PAC CLI exports, unpacks, packs and imports; the plugin covers what PAC cannot. Five `agent-companion-*` [skills](skills/) carry the delivery method: delivery context and a WIP ledger, segmented WIPs per story and transport group, a local edit loop with an overwrite check before every import, and close-out into transport solutions. The plugin's setup wizard exports the skills and copies the client configuration; Claude Code and GitHub Copilot in VS Code are tested. How the agent, the plugin, PAC CLI and the person fit together, step by step: [infographic](workflows/agent-companion-mcp-infographic.html) ([PNG](workflows/agent-companion-mcp-infographic.png)).

**Where it is going.** Phase 6 (version 1.2026.11.2) adds approvals scoped to an environment, a tenant or globally, an Active Approvals window, `update_web_resources` — direct updates in development, so that common web resource edits skip the slow solution round trip — and already-registered plug-in assemblies, steps and custom APIs in WIP solutions. Plug-in authoring — registration through WIP solutions, and mirroring and switching steps for side-loaded assemblies — is deferred to Phase 7, which starts with a spike. See the [spec](tooling/D365AgentCompanionMcp/SPEC.md#phase-6--planned-enhancements).

Install: XrmToolBox → *Tool Library* → search for *D365 Agent Companion MCP*. Conventions for agents using it are in [INSTRUCTIONS.md](INSTRUCTIONS.md#using-the-mcp).

---

## Where the AI runs: the tool taxonomy

The workflows are organized by a six-category taxonomy of **deployment context and execution model** — where the AI runs, not which model:

1. **General-Purpose AI Assistants** — Claude.ai, ChatGPT, M365 Copilot (Premium)
2. **Local / Desktop Automation Agents** — Claude Cowork, Computer Use, Operator
3. **Coding Assistants & Agentic Environments** — GitHub Copilot, Claude Code, Cursor
4. **Platform-Embedded Copilots** — M365 Copilot in apps, Copilot for Dynamics 365
5. **Agent Builder Frameworks / Orchestration Platforms** — Copilot Studio, Azure AI Foundry
6. **AI-Augmented Specialty Tools** — XrmToolbox AI plugins, ADO/GitHub PR Copilot

Categories 1 and 3 carry the developed workflows today; the rest are still in flux and do not integrate easily with other tools, so taxonomies 2, 4, 5 and 6 are staged in the matrix's [Not covered](workflows/ai-augmented-d365ce-activity-matrix.md#not-covered-taxonomies-other-than-1-and-3) section. Full definitions, characteristics, D365 relevance, and references: **[AI Tool Taxonomy](docs/ai-tool-taxonomy.md)**.

---

## Repository map

| Path | Description |
|------|-------------|
| [workflows/](workflows/) | The Activity × Tooling Matrix, infographics, and per-activity workflow guides |
| [workflows/1-general-purpose-assistants](workflows/1-general-purpose-assistants/README.md) | Workflows using web/desktop chat AI (e.g., Claude.ai, ChatGPT) |
| [workflows/3-coding-assistants](workflows/3-coding-assistants/README.md) | Workflows using IDE-embedded and CLI/agentic coding AI (e.g., GitHub Copilot, Claude Code, Cursor) |
| workflows/[2](workflows/2-desktop-automation-agents/) · [4](workflows/4-platform-embedded-copilots/) · [5](workflows/5-agent-builder-frameworks/) · [6](workflows/6-ai-augmented-specialty-tools/) | Pending: desktop automation agents, platform-embedded copilots, agent builder frameworks, AI-augmented specialty tools |
| [docs/](docs/) | Reference documentation, including the [AI Tool Taxonomy](docs/ai-tool-taxonomy.md), architecture notes, and decision records |
| [tooling/](tooling/) | Custom tooling: the [D365 Context Exporter](tooling/D365ContextExporter/README.md), and the [Agent Companion MCP](tooling/D365AgentCompanionMcp/README.md) — an XrmToolBox plugin giving a coding agent person-approved Dataverse operations, available in the XrmToolBox Tool Library ([spotlight](#spotlight-agent-companion-mcp)) |
| [skills/](skills/) | Reusable skills and reference guides for AI assistants |
| [tooling/scripts/](tooling/scripts/) | Utility scripts supporting AI-assisted tasks and automation |
| [INSTRUCTIONS.md](INSTRUCTIONS.md) | Conventions, hard rules, and working agreements for AI tools contributing to this repository |
| [CLAUDE.md](CLAUDE.md) · [AGENTS.md](AGENTS.md) · [.github/copilot-instructions.md](.github/copilot-instructions.md) | Per-tool entry points, each pointing at [INSTRUCTIONS.md](INSTRUCTIONS.md) as the single source of truth |

---

## Sections

- [AI Tool Taxonomy](docs/ai-tool-taxonomy.md)
- [Instructions for AI Tools](/INSTRUCTIONS.md)
