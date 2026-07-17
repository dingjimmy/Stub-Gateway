---
applyTo: "**/*"
description: "Use when drafting commit messages, commit title/body text, or when user asks to write a commit message."
---

When the user asks for a commit message, only draft the commit message text.
Do not stage files, do not run `git commit`, and do not invoke commit workflows unless the user explicitly asks to commit now (for example: "commit now", "create the commit", or "run git commit").
If intent is ambiguous, ask for confirmation before any commit action.

Always use Conventional Commits v1.0.0 format when drafting commit messages.

Header format:
- `<type>(<scope>): <description>`
- `<type>: <description>` when no scope applies

Rules:
- Use lowercase type.
- Use active imperative voice in the description (for example: "add", "fix", "update"), and keep it concise.
- Prefer describing user-visible behavior changes over internal implementation details, unless those details are integral to understanding the change.
- Use the language (e.g. terminology, wording) of the problem domain.
- If terms are ambiguous or conflicting, ask the user to clarify before drafting the commit message.
- Optional body and footer may be included when helpful.
- Use `BREAKING CHANGE:` in footer for breaking changes.
- This repository does not use commit scopes. Prefer the no-scope form: `<type>: <description>`.
- When drafting a commit message, consider the full current change set (staged, unstaged, and untracked files), not just the most recent edit or latest user prompt.

Allowed types:
- build
- ci
- chore
- docs
- feat
- fix
- perf
- refactor
- style
- test
