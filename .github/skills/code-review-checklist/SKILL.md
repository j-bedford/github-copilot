---
name: code-review-checklist
description: Apply the OrderManager team's code review checklist to any reviewed code. Use when asked to review, audit, or evaluate code for standards, quality, or correctness.
when_to_use: When the user asks to review, audit, or evaluate a piece of code.
allowed-tools: code_search readfile
---

# Code Review Checklist

When reviewing code, walk through these checks in order. Be terse.

1. **Naming** -- is every name descriptive and consistent with the rest of the codebase?
2. **Nullability** -- are nullable reference types used correctly? Any missing `?` or `!`?
3. **Async correctness** -- `async`/`await` used end-to-end? No `.Result` or `.Wait()`?
4. **Error handling** -- exceptions caught at the right layer? No swallowed errors?
5. **Tests** -- is there at least one test covering the new behavior?
6. **Performance** -- any obvious N+1 queries, allocations in hot paths, or sync-over-async?

Output format:
- OK for passing checks
- Consider for things to consider
- Blocker for blockers

End with a one-line verdict: ship / fix / rework.