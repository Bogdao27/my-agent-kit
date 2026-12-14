# Coding standards

These standards apply to code in the kit and in every case. For case code, also apply `cases/<case>/CODING_STANDARDS.md` when it exists. It adds to these rules.

## Rules

Each rule needs judgement.

1. **Names** state their purpose and use the terms of the relevant glossary, found through [domain.md](docs/agents/domain.md).
2. **Comments** explain the reason behind a non-obvious decision. The code itself shows what it does.
3. **Reuse** existing logic and keep shared logic in one place.
4. **Scope.** Keep changes within the task. Offer incidental findings as a separate proposal.
5. **Dependencies.** Justify each new dependency and get the user's agreement, as in [Decisions](docs/agents/implementation.md#decisions).
6. **Complexity** matches the task. Build for current requirements only.

## Checked by tools

These rules are separate from the ones above: [kit validation](docs/agents/validation.md) checks them mechanically. Follow its report.

- PowerShell syntax, and UTF-8 with BOM for scripts containing Cyrillic: [PowerShell.ps1](scripts/kit/checks/PowerShell.ps1).
- Valid JSON without duplicate keys in the machine registry, `case.json` and project Claude settings: [Json.ps1](scripts/kit/Json.ps1).

## Evolving the standards

When a problem recurs, propose an automated check if one is possible. Otherwise propose a rule for this file or the case file, or an ADR for an application design question. Add a new rule or ADR only with the user's agreement.
