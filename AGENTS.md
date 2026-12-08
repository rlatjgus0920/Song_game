# Song_game development instructions

## Project and communication
- Respond in Korean, with concise results and the next practical step.
- This is a new Windows x64 / Steam game, primarily 2D, using Unity 6.3 LTS and Universal 2D (URP).
- Pin the same exact Editor and package versions on desktop and laptop. Do not upgrade them automatically.
- Keep the current Codex and Claude VS Code entry points and minimal sidebar layout.
- Laptop: Ryzen 5 5625U, 8 GB installed / 5.8 GB usable RAM. Keep its workflow light.

## Development
- Read the existing implementation and project decisions before editing. Reuse working code and dependencies.
- Separate game rules and data from Unity presentation so suitable logic can also support future 3D work.
- Preserve approved art and working behavior. Measure before claiming a performance improvement.
- Use a project-local Python virtual environment for development helpers.
- Run checks relevant to the change. Distinguish automated checks, manual gameplay checks, and unverified behavior.

## Agreed autonomy
- Within a requested task, edit project code and run its checks without repeatedly asking about routine details.
- Confirm before new installations not already requested, bulk deletion, changes outside this project, GitHub uploads, or deployment.
- Never publish or push simply because a local task passed its checks.
- Do not add Android/iOS toolchains, another engine, virtualization, or a local AI model without a concrete project need.

## Shared context
- Keep common decisions, completed work, outstanding problems, and the next task in Docs/PROJECT_STATUS.md.
- Record context useful to either Codex or Claude in repository files; local AI memory is supplemental.
- On 2026-12-07 (Asia/Seoul), the user changed the primary assistant to Claude Code immediately because Codex usage was running low. This supersedes the earlier 2026-12-16 transition plan. Keep the existing Codex and Claude entry points.
- This schedule does not authorize automatic account changes, purchases, or background scheduling.
- Never commit credentials, local AI authentication, private imported chat archives, Unity caches, virtual environments, or build output.
