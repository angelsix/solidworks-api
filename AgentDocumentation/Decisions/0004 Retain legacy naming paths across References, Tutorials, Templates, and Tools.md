# 0004 Retain legacy naming paths across References, Tutorials, Templates, and Tools

Status: Accepted
Date: 2026-12-07

## Context

guard repo naming flags 18 legacy paths: References/2016 through References/2023 (6 folders), Tutorials/01-BlankAddin through Tutorials/08-StandAlone (8 folders), and 4 PNG files under Templates/VSIX Installer and Tools/Addin Installer.

## Decision

Leave all 18 legacy paths untouched as-is and apply current naming conventions only to new files and folders.

## Alternatives considered

Renaming all 18 paths and updating every .csproj HintPath, VSIX manifest, WPF XAML reference, GuardChecks.json entry, and external tutorial link.

## Consequences

Preserves .csproj interop hint paths, public YouTube tutorial links, and Windows-only VSIX/WPF packaging that cannot be verified on macOS, while keeping new additions compliant.
