# solidworks-api

Home of SolidDna (`AngelSix.SolidDna`), a C# SDK that wraps the SolidWorks COM API in disposable .NET classes so developers can build safer, modern SolidWorks add-ins and plug-ins. Distributed as the `AngelSix.SolidDna` NuGet package (`net472`, v1.0.1.13) alongside VSIX Visual Studio templates, worked tutorial projects, standalone helper tools, and a script runner.

## Critical rules

- Code age warning: this codebase is old and predates many SolidWorks API changes. Before any substantive coding work, run an upgrade confirmation check against the target SolidWorks API version for deprecated or removed APIs and breaking changes.
- COM disposal is the primary invariant: every raw SolidWorks COM interop object (`ModelDoc2`, `Component2`, and similar) must be wrapped in `SolidDnaObject<T>` and released through `SolidDnaObjectDisposal`. Reaching for `UnsafeObject` transfers manual disposal responsibility to the caller; leaks hang or crash SolidWorks.
- Keep the SDK target on `net472` and Windows-only: add-ins load in-process inside `sldworks.exe`, which ignores add-in binding redirects and uses exact-version assembly resolution via `SolidDna`. Do not bump `Newtonsoft.Json` (10.0.1 via `Dna.Framework`) or `System.Net.Http` without a version-tolerant resolver and a Windows SolidWorks test pass.
- Guard one-time setup in add-in lifecycle handlers: `ConnectedToSolidWorks` and `DisconnectedFromSolidWorks` can fire more than once across unload and reload cycles.
- Mind macOS case sensitivity: folders mix `SolidDna` and `SolidDNA` casing across projects. Always check exact paths with `git ls-files` rather than assuming casing.
- Keep consumers in step: tutorials and VSIX templates contain duplicated example code. When the public SDK surface or `Version`/`AssemblyVersion` in `AngelSix.SolidDna.csproj` changes, review `Templates/` and `Tutorials/`.
- Leave legacy paths as-is: `References/<year>`, `Tutorials/01-...` through `08-StandAlone`, and legacy VSIX/tool PNG assets are referenced by `.csproj` hint paths, `GuardChecks.json`, and public YouTube tutorials. Follow current naming conventions only for new files and folders.

## Project structure

16 `.sln` files and 18 `.csproj` files total; `SolidDna/` is the product and the rest are consumers, templates, and utilities.

- `SolidDna/AngelSix.SolidDna/`: the SDK (`AngelSix.SolidDna.sln`, `net472`, depends on `Dna.Framework`). Core subsystems under `SolidWorks/`: `Integration/` (`AddInIntegration`, `PlugInIntegration`, `AppDomainBoundary`, `ComRegisterAddinIntegration`, `TaskpaneIntegration`, `SolidDnaPlugIn`), `Application/` (`SolidWorksApplication`), `Models/` (`Model`, `Component`, `Configuration`, `Drawing`, `Feature`, `PackAndGo`, `Saving`), `CommandManager/`, `Taskpane/`, `Annotations/`, `CustomProperties/`, `Mass/`, `Material/`, `SelectionManager/`, and `Core/` (`SolidDnaObject`, `SolidDnaObjectDisposal`). Cross-cutting helpers live in `DependencyInjection/` (`IoCContainer`), `Errors/`, `Localization/`, `Async/`, and `File/`.
- `ScriptRunner/SolidDNA.ScriptRunner/`: SolidWorks add-in with a WPF taskpane for running ad-hoc C# scripts inside SolidWorks.
- `Templates/`: Visual Studio project templates (`SolidDna.Blank`, `SolidDNA.StandAlone`, `SolidDna.WPF.Blank`) and `VSIX Installer/` (`SolidDNA.Templates`).
- `Tutorials/`: worked examples `01-BlankAddin` through `08-StandAlone` paired with the AngelSix YouTube series.
- `Tools/`: Windows WPF utilities `Addin Installer` (COM add-in registration) and `CommandManager Icon Generator` (ribbon sprite sheets).
- `References/` and `Resources/`: SolidWorks interop assemblies (`2016` through `2023`; SDK currently references `2020`) and shared assets.
- `Scripts/`: `clean-build-artifacts.sh` and `common.sh`.

## Build and run

- Building and running require Windows with .NET Framework 4.7.2 targeting packs and SolidWorks (for runtime verification). There is no macOS runnable UI or automated test suite (`demoRun.none` and empty `test.commands` in `AgentDocumentation/GuardChecks.json`).
- All 16 solution build commands are listed in `AgentDocumentation/GuardChecks.json`.
- Before changing a public SDK member, compute live blast radius across the solution with `guard cs impact` or `contextmap impact --member "<Type.Member>" --solution SolidDna/AngelSix.SolidDna/AngelSix.SolidDna.sln`.
- Key add-in startup flow in `AddInIntegration.ConnectToSW`: `ConfigureServices` -> `PreConnectToSolidWorks` -> `PreLoadPlugIns` -> `ApplicationStartup` -> `ConnectedToSolidWorks` (fanning out to `PlugInIntegration.ConnectedToSolidWorks`), and `DisconnectedFromSolidWorks` on unload.

## Agent files

- `AgentDocumentation/Project.md`: this brief (auto-injected every session).
- `AgentDocumentation/Glossary.md`: domain terminology and SDK terms.
- `AgentDocumentation/Decisions/`: architectural decision records (`guard docs decisions .`).
- `AgentDocumentation/Memory.md`: curated long-term project memory.
- `AgentDocumentation/Sessions/`: per-session reflection notes.
- `AgentDocumentation/GuardChecks.json` and `AgentDocumentation/DepsBaseline.json`: repo gate configuration, house-rule choices, and dependency audit baselines.
