# Project Wellness
Status: READY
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
- [ ] 1. Run the project-brief skill with Luke to replace the placeholder AgentDocumentation/Project.md and retire the legacy prose AgentDocumentation/ContextMap.md once any useful orientation is folded in. [risk: low]
    - Done when: Needs a person: Luke completes the project-brief interview so AgentDocumentation/Project.md replaces the TODO stub and guard docs project-knowledge . no longer marks it STALE.
- [ ] 2. Review and refresh AgentDocumentation/Glossary.md against the current codebase so it is no longer stale. [risk: low]
    - Done when: guard docs project-knowledge . exits 0 without flagging Glossary.md as STALE.
- [ ] 3. Create AgentDocumentation/Decisions/ and record the settled architectural choices for this repo (net472 target, Windows-only SolidWorks hosting, dependency baselines). [risk: low]
    - Done when: guard docs project-knowledge . exits 0 without flagging AgentDocumentation/Decisions as missing.
- [ ] 4. Record Luke's decision (on or no) for the four undecided house rules (locks, comments, standards, project) in AgentDocumentation/GuardChecks.json. [risk: low]
    - Done when: Needs a person: Luke chooses on or no for locks, comments, standards and project in AgentDocumentation/GuardChecks.json so guard repo house-rules . reports zero UNDECIDED rules.
- [ ] 5. Decide how to handle the 18 legacy naming findings reported by guard repo naming . across References/, Templates/, Tools/ and Tutorials/. [risk: low]
    - Done when: Needs a person: Luke decides for each group in guard repo naming . whether to rename with all references updated or leave legacy paths as-is.

## Feedback notes
{{Optional: consolidate live testing feedback here before folding it back into tasks/decisions.}}

## Decisions and trade-offs
- Groundwork skills (`project-brief`, `project-glossary`) are never auto-run during a wellness pass because they require interviewing Luke.
- Legacy renames are never applied unilaterally because `References/<year>` folders are referenced by `.csproj` hint paths and `Tutorials/01-…` folders are referenced by `AgentDocumentation/GuardChecks.json` and public YouTube videos.
- House rules (`locks`, `comments`, `standards`, `project`) are left `UNDECIDED` until Luke explicitly chooses `on` or `no` for each.

## Pinned terms

## Agent activity log
- 2026-12-05: Task 3 edited by `guard plan edit-task`.
- 2026-12-05: Task 2 edited by `guard plan edit-task`.
- 2026-12-05: Status changed from `BRAINSTORMING` to `READY` by `guard plan set-status`.
- 2026-12-05: Added 5 task(s) by `guard plan add-tasks`.

## Model authorship
- 2026-12-05: gemini-4-neon-medium — created plan, set section "The idea", set section "Rough approach", set section "Findings", set section "Open questions", added 5 tasks, set status to READY, edited task 2, edited task 3, set section "Decisions and trade-offs"
