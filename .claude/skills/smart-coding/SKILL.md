---
name: smart-coding
description: Keep code changes minimal and purposeful in Song_game. Use when writing or refactoring code to avoid unnecessary files, abstractions, dependencies or speculative features.
---

# Smart coding

Reconstructed from the user's Codex `smart-coding` skill ("prevent unnecessary code"); the original text was not recovered.

1. Solve the requested problem with the smallest correct change. No speculative features or "future-proof" layers the design does not call for yet.
2. Reuse existing code, packages and helpers before adding new ones. Ask before adding a new package or tool.
3. Do not create new files, folders or scripts unless they have a clear owner and purpose.
4. Delete dead code you introduced; do not leave commented-out blocks.
5. Prefer clear names and straightforward control flow over clever code. Comment only non-obvious reasons.
6. Keep diffs focused: no unrelated reformatting or renames.
