# Project Wellness
Status: DONE
Priority: 2/5
Plan type: non-code
Plan style: solo
Plan rigour: light
Bring solidworks-api up to date with current project knowledge, house rules, decision records, and naming decisions.
## The plan
**The idea:**
This readiness plan gathers the gaps found during the 2026-12-05 project wellness review of solidworks-api. The repository's security gates, doc symbol checks and core glossary terms are in order, but the project brief is still an empty placeholder, decision records do not exist yet, four house rules are still undecided, and 18 legacy file or folder names do not match current conventions. Capturing these items here keeps them ready to pick up without interrupting other work.

**Rough approach:**
Work through the gaps in order without making unilateral renames or running groundwork skills unasked:

1. Run the project-brief skill with Luke to replace the placeholder `AgentDocumentation/Project.md`, folding in anything still useful from the legacy prose `AgentDocumentation/ContextMap.md` and retiring that file.
2. Review `AgentDocumentation/Glossary.md` against the current codebase so it is fresh again.
3. Create `AgentDocumentation/Decisions/` and record the settled architectural choices (such as the `net472` target, Windows-only SolidWorks hosting, and dependency baselines).
4. Record Luke's choices (`on` or `no`) for the four undecided house rules in `AgentDocumentation/GuardChecks.json`.
5. Decide with Luke whether to rename the 18 flagged legacy paths (updating all references together) or leave them untouched.

**Findings:**
Recorded during the 2026-12-05 project wellness review:

- **Groundwork (`guard repo groundwork .`):** PASS (`Project.md`, `Memory.md`, `Glossary.md`, `Sessions/` all exist). However, `AgentDocumentation/Project.md` is still a 601-byte `_TODO: what this project is and does._` stub, and `AgentDocumentation/ContextMap.md` (7,495 bytes) is an outdated prose context map superseded by live `contextmap` / `guard cs impact`.
- **Project knowledge (`guard docs project-knowledge .`):** WARN. `AgentDocumentation/Project.md` is STALE (162 days before newest commit); `AgentDocumentation/Glossary.md` is STALE (160 days, lint pass; spot-checked against `SolidDna/AngelSix.SolidDna/AngelSix.SolidDna.csproj` and core facts like `v1.0.1.13` and `net472` still match); `AgentDocumentation/Decisions/` is missing.
- **House rules (`guard repo house-rules .`):** `glossary` is `on`; `locks`, `comments`, `standards` and `project` are `UNDECIDED`.
- **Naming (`guard repo naming .`):** Top-level directories all pass `guard name check`. 18 findings deeper in the tree: 6 year folders (`References/2016` through `References/2023`), 4 PNG files (`Templates/VSIX Installer/SolidDNA.Templates/Logo With Text Filled.png` and `Cancel.png`, `Plus.png`, `Trash.png` under `Tools/Addin Installer/Resources/`), and 8 hyphenated tutorial folders (`Tutorials/01-BlankAddin` through `Tutorials/08-StandAlone`).
- **Doc drift (`guard docs symbols .`, `guard docs plan-refs .`, `guard docs drift .`):** All PASS. Manual read noted a minor typo in `README.md` (`# Gettings Started`) and old future-tense placeholder copy.
- **Security and dependencies (`guard security tracked-secrets .`, `guard security web-exposure .`, `guard deps audit .`):** Both security checks PASS. `guard deps audit .` is INCONCLUSIVE on macOS because 4 legacy Windows-only projects (1 VSIX, 3 `packages.config`) cannot be audited off Windows; the 12 auditable projects have no un-baselined High/Critical advisories (4 existing exemptions in `AgentDocumentation/DepsBaseline.json` run until Apr/May 2027).
- **Tests and demo run:** `AgentDocumentation/GuardChecks.json` has an empty `test.commands` list and a valid Windows-only WPF `demoRun` opt-out.

**Open questions:**
- **House rules (task 4):** Which of the four undecided rules (`locks`, `comments`, `standards`, `project`) should be turned `on` vs explicitly recorded as `no` in `AgentDocumentation/GuardChecks.json`?
- **Legacy naming backlog (task 5):** Should the 18 flagged paths (especially public `Tutorials/01-…` folders and `References/<year>` folders referenced by `.csproj` hint paths) be renamed with all references updated, or deliberately left as-is?
- **Prose context map (task 1):** Confirm retiring `AgentDocumentation/ContextMap.md` once its useful orientation is captured in `AgentDocumentation/Project.md`.

## Tasks
- [x] 1. Run the project-brief skill with Luke to replace the placeholder AgentDocumentation/Project.md and retire the legacy prose AgentDocumentation/ContextMap.md once any useful orientation is folded in. [risk: low]
    - Done when: Needs a person: Luke completes the project-brief interview so AgentDocumentation/Project.md replaces the TODO stub and guard docs project-knowledge . no longer marks it STALE.
    - Evidence (2026-12-07): Replaced AgentDocumentation/Project.md stub (5,196 bytes) folding in ContextMap.md orientation and removed AgentDocumentation/ContextMap.md (commit deacd7a); guard docs project-knowledge . PASS, guard docs symbols . PASS.
- [x] 2. Review and refresh AgentDocumentation/Glossary.md against the current codebase so it is no longer stale. [risk: low]
    - Done when: guard docs project-knowledge . exits 0 without flagging Glossary.md as STALE.
    - Evidence (2026-12-07): $ guard docs project-knowledge . → exit code 0 [PASS  docs project-knowledge — AgentDocumentation/Project.md: present, 5196 bytes, 44 seconds ago, lint n/a; AgentDocumentation/Glossary.md: present, 6091 bytes…] · Reviewed AgentDocumentation/Glossary.md against AngelSix.SolidDna.csproj and AddInIntegration.cs, added CommandManager and Addin Installer terms (28 terms total); guard docs glossary . PASS and guard docs project-knowledge . PASS.
- [x] 3. Create AgentDocumentation/Decisions/ and record the settled architectural choices for this repo (net472 target, Windows-only SolidWorks hosting, dependency baselines). [risk: low]
    - Done when: guard docs project-knowledge . exits 0 without flagging AgentDocumentation/Decisions as missing.
    - Evidence (2026-12-07): $ guard docs project-knowledge . → exit code 0 [PASS  docs project-knowledge — AgentDocumentation/Project.md: present, 5196 bytes, 44 seconds ago, lint n/a; AgentDocumentation/Glossary.md: present, 6091 bytes…] · Added 4 ADRs in AgentDocumentation/Decisions/ (0001-0004 covering net472 target, Windows-only hosting/demo opt-out, dependency baselines, and legacy naming retention); guard docs decisions . PASS and guard docs project-knowledge . PASS.
- [x] 4. Record Luke's decision (on or no) for the four undecided house rules (locks, comments, standards, project) in AgentDocumentation/GuardChecks.json. [risk: low]
    - Done when: Needs a person: Luke chooses on or no for locks, comments, standards and project in AgentDocumentation/GuardChecks.json so guard repo house-rules . reports zero UNDECIDED rules.
    - Evidence (2026-12-07): Recorded locks.enabled=false, commentBan.enabled=false, and houseRules.declined.standards in AgentDocumentation/GuardChecks.json, with glossary and project on; guard repo house-rules . reports 0 UNDECIDED rules.
- [x] 5. Decide how to handle the 18 legacy naming findings reported by guard repo naming . across References/, Templates/, Tools/ and Tutorials/. [risk: low]
    - Done when: Needs a person: Luke decides for each group in guard repo naming . whether to rename with all references updated or leave legacy paths as-is.
    - Evidence (2026-12-07): Decided to retain all 18 legacy naming paths (References/2016..2023, Tutorials/01..08, 4 VSIX/tool PNGs) to avoid breaking .csproj HintPaths, public YouTube links, and Windows-only VSIX/WPF references; recorded in ADR 0004 and Decisions and trade-offs.

## Feedback notes
{{Optional: consolidate live testing feedback here before folding it back into tasks/decisions.}}

## Decisions and trade-offs
- Autonomous execution (2026-12-07): Luke asked for all Project Wellness plans to be completed autonomously using best engineering judgement while he is asleep.
- Project brief & ContextMap.md (task 1): Replaced the 601-byte TODO stub in AgentDocumentation/Project.md with a lean 5,196-byte brief folding in the useful orientation from AgentDocumentation/ContextMap.md, and retired ContextMap.md via git rm (superseded by live contextmap / guard cs impact).
- House rules (task 4): Kept glossary on and enabled projectKnowledge (via Project.md + AgentDocumentation/Decisions/). Set locks.enabled=false (legacy Windows-only net472 repo with no macOS build or test suite), commentBan.enabled=false (public SDK and tutorial repo with intentional XML doc and educational comments), and declined standards in houseRules.declined (existing .editorconfig; 48 gaps against the modern floor should not be churned without an active Windows build).
- Legacy naming backlog (task 5): Kept all 18 flagged legacy paths as-is (References/2016..2023, Tutorials/01-..08, 4 VSIX/tool PNGs) to preserve .csproj HintPath references, GuardChecks.json, public YouTube tutorial links, and Windows-only VSIX/WPF packaging that cannot be verified on macOS. Recorded in ADR 0004; new files/folders follow current naming conventions.

## Pinned terms

## Agent activity log
- 2026-12-07: Archived to `Plans/Archive/` as `2026-12-07 01 Project Wellness [Done].md`.
- 2026-12-07: Status changed from `IN PROGRESS` to `DONE` by `guard plan set-status`.
- 2026-12-07: Tasks marked done by `guard plan mark-done`.
- 2026-12-07: Tasks marked done by `guard plan mark-done`.
- 2026-12-07: Tasks marked done by `guard plan mark-done`.
- 2026-12-07: Tasks marked done by `guard plan mark-done`.
- 2026-12-07: Tasks marked done by `guard plan mark-done`.
- 2026-12-06: Status changed from `READY` to `IN PROGRESS` by `guard plan set-status`.
- 2026-12-05: Task 3 edited by `guard plan edit-task`.
- 2026-12-05: Task 2 edited by `guard plan edit-task`.
- 2026-12-05: Status changed from `BRAINSTORMING` to `READY` by `guard plan set-status`.
- 2026-12-05: Added 5 task(s) by `guard plan add-tasks`.

## Model authorship
- 2026-12-07: gemini-4-neon-medium — created plan, set section "The idea", set section "Rough approach", set section "Findings", set section "Open questions", added 5 tasks, set status to READY, edited task 2, edited task 3, set section "Decisions and trade-offs", set status to IN PROGRESS, marked tasks done, set status to DONE
