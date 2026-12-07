# 0001 Target .NET Framework 4.7.2 for AngelSix.SolidDna

Status: Accepted
Date: 2026-12-07

## Context

AngelSix.SolidDna add-ins load in-process into SolidWorks (sldworks.exe) via COM and depend on Dna.Framework and SolidWorks COM interop assemblies.

## Decision

Keep AngelSix.SolidDna targeting net472 rather than migrating to modern .NET.

## Alternatives considered

Migrating to .NET 8/10 or multi-targeting net472 and modern .NET.

## Consequences

Remains compatible with the SolidWorks host process and existing templates/tutorials. Builds and runtime verification require Windows .NET Framework 4.7.2 targeting packs.
