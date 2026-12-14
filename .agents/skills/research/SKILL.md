---
name: research
description: Investigate a question against high-trust primary sources and answer in the shape the question needs, from a chat answer to findings for a spec. Use when the user wants a topic researched, docs or API facts gathered, or reading legwork delegated to a background agent.
---

Investigate the question against **primary sources** (official docs, source code, specs, first-party APIs), not a secondary write-up of them. Follow every claim back to the source that owns it, and cite that source beside the claim.

Delegate to a **background agent** with a fresh context window when the reading is long enough to hold up other work, or when the user asks for it. Answer a quick question yourself.

## Result

Shape the result by the question:

| Question | Result |
| --- | --- |
| Simple | An answer in chat |
| Comparison | A table with a recommendation |
| Complex investigation | A temporary report: one Markdown file in the system temp directory (`$env:TEMP`), with its full path given to the user |
| For a spec | Findings folded into the spec draft |
| Long-term decision | A proposed ADR, written with `domain-modeling` once the user agrees |

Write a file into the repository only when the user agrees to it. Then save it where the repo already keeps such notes, matching the existing convention, and say where it went.
