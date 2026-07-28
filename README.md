# From Zero To Hero: Boosting Developer Productivity with AI Using GitHub Copilot

Starter files and fully finished sample solutions for my "From Zero To Hero:
Boosting Developer Productivity with AI Using GitHub Copilot" course. 

To get started, [read the setup guide in SETUP.md](SETUP.md), in the root
folder. It walks you through the tools you need, how to open the two demo
solutions, and how to get the OrderManager API running locally against its
SQLite database. 

A quick word on the codebases:

- **AIDemoLibrary**: a tiny class library (`Person`, `Order`, `OrderLine`,
  `AccountingService`) used in the early sections to learn how to talk to
  Copilot without any codebase complexity getting in the way.
- **OrderManager**: the realistic ASP.NET Core Minimal API we use for the rest
  of the course; understanding it, building features, testing, debugging,
  profiling, committing, reviewing, and extending Copilot with agents, skills,
  and MCP servers.

And most of all: enjoy the course!

Kevin.

# URL Index

Throughout the course I refer to a variety of links. This is an overview of all
those links (and more), so you don't have to type them out ;-)

### Section 1: Course Introduction

No links.

### Section 2: Getting Started

- [GitHub Copilot](https://github.com/features/copilot): product page for
  GitHub Copilot, including plans and the free tier.
- [GitHub Copilot in the CLI](https://docs.github.com/en/copilot/how-tos/set-up/install-copilot-in-the-cli):
  how to install and use the Copilot extension for the GitHub CLI.

### Section 3: Taking Your First Steps with Copilot

- [How GitHub Copilot works](https://docs.github.com/en/copilot/concepts/completions/code-suggestions):
  background on inline completions and how suggestions are produced.

### Section 4: Prompts, Prompt Engineering & Context Engineering

- [About custom instructions for GitHub Copilot](https://docs.github.com/en/copilot/how-tos/configure-custom-instructions/add-repository-instructions):
  how repository-level custom instructions work.
- [Prompt engineering for Copilot Chat](https://docs.github.com/en/copilot/concepts/prompt-engineering-for-copilot-chat):
  GitHub's guidance on writing better prompts.

### Section 5: Understanding Your Codebase & Implementing Features

- [Copilot Chat modes in Visual Studio](https://learn.microsoft.com/en-us/visualstudio/ide/copilot-chat-context?view=vs-2026):
  overview of Ask, Plan, and Agent modes in Visual Studio.

### Section 6: Polishing Your Codebase with Copilot

No links.

### Section 7: Evaluating and Choosing AI Models

- [Model comparison](https://docs.github.com/en/copilot/reference/ai-models/model-comparison):
  the official GitHub reference for which models are available in Copilot and
  what they're recommended for. Bookmark this one.

### Section 8: Working with Specialized Agents: Debugging, Profiling and More

- [Caveman](https://github.com/JuliusBrussee/caveman): open-source
  custom-instruction project that makes Copilot terse to save output tokens.
- [About billing for GitHub Copilot](https://docs.github.com/en/copilot/concepts/billing/copilot-requests):
  how usage-based billing and AI Credits work.

### Section 9: Committing, PRs, and Code Review

- [Configuring coding guidelines for Copilot code review](https://docs.github.com/en/copilot/how-tos/use-copilot-agents/request-a-code-review/configure-coding-guidelines):
  set up natural-language team conventions Copilot enforces on every review.

### Section 10: Extending Copilot with Agents and Skills

- [Principal software engineer agent (awesome-copilot)](https://github.com/github/awesome-copilot/blob/main/agents/principal-software-engineer.agent.md):
  the community agent we import and translate to Visual Studio tool names.
- [Custom agents in Visual Studio 2026](https://learn.microsoft.com/en-us/visualstudio/ide/copilot-specialized-agents?view=vs-2026):
  reference for `.agent.md` files and Visual Studio tool names.
- [Custom agents in VS Code](https://code.visualstudio.com/docs/copilot/customization/custom-agents):
  the VS Code equivalent, for comparing tool-name conventions.
- [VS Code chat tools cheat sheet](https://code.visualstudio.com/docs/agents/reference/ai-features-cheat-sheet#_chat-tools):
  the VS Code chat tools list referenced during the tool-name translation.
- [Agent skills (Microsoft Agent Framework)](https://learn.microsoft.com/en-us/agent-framework/agents/skills?pivots=programming-language-csharp):
  the extended skill frontmatter field set (`allowed-tools`, `compatibility`,
  `license`, `metadata`).
- [Agent skills in VS Code](https://code.visualstudio.com/docs/copilot/customization/agent-skills):
  how `SKILL.md` skills are discovered and activated.
- [github/awesome-copilot](https://github.com/github/awesome-copilot): curated
  collection of agents, prompts, instructions, and MCP servers.
- [groupzer0/vs-code-agents](https://github.com/groupzer0/vs-code-agents):
  community collection of `.agent.md` files for various workflows.

### Section 11: Extending Copilot with MCP Servers

- [Model Context Protocol](https://modelcontextprotocol.io/): the official MCP
  specification and documentation.
- [MCP SDK for .NET](https://github.com/modelcontextprotocol/csharp-sdk): the
  C# SDK we use to build our own MCP server.
- [MCP servers in Visual Studio](https://learn.microsoft.com/en-us/visualstudio/ide/mcp-servers?view=vs-2026):
  how to configure MCP servers with `.mcp.json` in Visual Studio 2026.
- [github/awesome-copilot (MCP servers)](https://github.com/github/awesome-copilot):
  the MCP servers section of the curated list.
