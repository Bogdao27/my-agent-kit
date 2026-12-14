---
name: prototype
description: Build a throwaway prototype to answer a design question. Use when the user wants to sanity-check whether a state model or logic feels right, or explore what a UI should look like.
---

# Prototype

A prototype is **throwaway code that answers a question**. The question decides the shape.

## Pick a branch

Identify which question is being answered, using the user's prompt, the surrounding code, or by asking if the user is around:

- **"Does this logic / state model feel right?"** → read [LOGIC.md](LOGIC.md).
- **"What should this look like?"** → read [UI.md](UI.md).

The two branches produce very different artifacts, so getting this wrong wastes the whole prototype. If the question is genuinely ambiguous and the user isn't reachable, default to whichever branch better matches the surrounding code (a backend module → logic; a page or component → UI) and state the assumption at the top of the prototype.

## Modes

A prototype runs in one of three modes. It starts temporary.

- **Temporary** (default): the prototype lives in a new folder under the system temp directory (`$env:TEMP`), outside the repository. A prototype that needs the surrounding app (a UI variant on an existing page) works in a disposable copy there: a detached worktree of the repository. Give the user the folder path; nothing is committed. Once the answer is captured, remove a detached worktree with `git worktree remove <path>` unless the user keeps it.
- **Kept**: when the user agrees to keep the prototype as a primary source, commit it to a separate branch that is never merged, and leave a context pointer to that branch on the related ticket or spec.
- **Accepted**: once the prototype has answered its question, carry the verdict and the question it settled into the spec, with a decision-rich snippet where prose falls short. The real code changes later, through the spec and its tickets.

## Rules that apply to both

1. **Sandboxed.** The prototype leaves the working installation, user data and the main checkout untouched. It reads stubs or copies of data and writes only inside its own folder.
2. **Clearly marked as throwaway.** Inside a repository copy, place the prototype next to the module or page it's prototyping for, so context is obvious, but name it so a casual reader can see it's a prototype, not production. For throwaway UI routes, obey whatever routing convention the project already uses; don't invent a new top-level structure.
3. **Trivial to run.** A UI prototype starts from one command in the project's task runner: `pnpm <name>`, `python <path>`, `bun <path>`, etc. A logic demo is a single HTML file the user double-clicks. Either way, no thinking required to start it.
4. **No persistence by default.** State lives in memory. Persistence is the thing the prototype is _checking_, not something it should depend on. If the question explicitly involves a database, hit a scratch DB or a local file inside the prototype's folder with a clear "PROTOTYPE, wipe me" name.
5. **Skip the polish.** No tests, no error handling beyond what makes the prototype _runnable_, no abstractions. The point is to learn something fast.
6. **Surface the state.** After every action (logic) or on every variant switch (UI), print or render the full relevant state so the user can see what changed.
7. **Capture the answer when done.** Report the verdict and the question it settled, then ask which mode comes next: accepted, kept, or both. Without an answer, the prototype stays temporary.
