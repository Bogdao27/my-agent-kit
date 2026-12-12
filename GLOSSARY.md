# Agent Kit

Shared vocabulary for the **Kit**, the **Cases** it supports and the **Machines** where agents work.

## Language

### Kit and cases

**Kit**:
The skills, settings, instructions and development workflow shared by all **Cases**. The **Kit** has no **Case machine**.
_Avoid_: framework, template, root project

**Case**:
One project served by the **Kit**, with its own glossary, decisions and **Case machine**.
_Avoid_: project, repo, workspace

### Machines

**Machine**:
A computer where agents work, known within the **Kit** by a stable name.
_Avoid_: host, PC, environment, workstation

**Machine profile**:
The description of a **Machine**'s **Tracker**, contribution workflow and toolchain constraints.
_Avoid_: machine config, settings, environment file

**Case machine**:
The single **Machine** assigned to a **Case** for development and tracking, initially the one where the **Case** was created.
_Avoid_: home machine, home, owner machine, primary machine

**Tracker**:
The place where specs and tickets are maintained for work governed by a **Machine profile**.
_Avoid_: backlog, board, issue system
