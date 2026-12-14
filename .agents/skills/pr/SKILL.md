---
name: pr
description: "Use when writing a PR body."
metadata:
  credits:
    skill: show-me
    author: Dex Horthy
    organisation: Humanlayer
    url: "https://github.com/humanlayer/skills/blob/main/plugins/show-me/skills/show-me/SKILL.md"
---

Write the PR body from the repository's [PR template](../../../.github/pull_request_template.md). Keep its section headings and follow its comments for what each section holds and which empty sections to drop. [Implementation step 5](../../../docs/agents/implementation.md#steps) says what the body carries.

## Rules

- **Russian.** Write the body in Russian, briefly and without preamble. Name domain concepts with the glossary terms found through [domain.md](../../../docs/agents/domain.md).
- **«Что изменилось».** Pick the smallest view that makes the key point clear and place it beside the text it supports: pseudocode, a call tree, a shallow file tree, Mermaid, or a `diff` of one of these when the surrounding shape already exists. Keep only the calls, files and states the reviewer needs; one view is usually enough. For an interface change, add screenshots before and after.
- **«Проверки».** Give every required check its status and the commit it ran on, as [Checks](../../../docs/agents/implementation.md#checks) defines. Back the change with evidence: the test that went from red to green, console output.
- **«Ревью».** Report the running list of findings with their outcomes: fixed, or dismissed with the reason, and the result of the final re-review.
- **«Риски и откат».** Name what could break and how far it reaches, and say whether the change is a two-way door, cheap to roll back, or a one-way door such as a destructive action or data migration. Give the rollback steps.
- **Current.** After every change to the branch, update the body: the commit, the check statuses and the review results.
