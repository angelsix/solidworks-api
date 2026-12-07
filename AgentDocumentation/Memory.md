# solidworks-api project memory

Long-term, curated memory for the solidworks-api project: decisions, context, and progress that must survive across sessions. Keep it tight — it's read every session. Append entries to the Log; update in place when something changes. Per-session reflections live in `Sessions/`, not here. The universal cross-project log lives in the global `AgentDocumentationGlobal/Memory.md`.

## Format

```
### YYYY-MM-DD: Short title

Category: Decision | Context | System change

[1 to 3 sentences.]
```

## Log

### 2026-05-28: AgentDocumentation layout adopted

Category: System change

This project had no agent docs at the root. Created the standard `AgentDocumentation/` folder (`Project.md` + `Memory.md` + `Sessions/`) as part of a repo-wide cleanup. `Project.md` is a stub to be fleshed out.

### 2026-12-07: Project Wellness completed autonomously

Category: Decision

Replaced the `Project.md` stub with a full project brief, retired the superseded `ContextMap.md`, refreshed `Glossary.md`, added four ADRs under `AgentDocumentation/Decisions/`, and settled house rules in `GuardChecks.json` (`glossary`/`project` on; `locks`/`comments`/`standards` declined for this legacy Windows-only `net472` repo). Left all 18 legacy naming paths untouched to preserve `.csproj` hint paths, YouTube tutorial links, and Windows-only VSIX/WPF references.
