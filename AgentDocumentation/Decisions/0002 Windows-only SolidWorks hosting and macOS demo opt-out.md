# 0002 Windows-only SolidWorks hosting and macOS demo opt-out

Status: Accepted
Date: 2026-12-07

## Context

SolidWorks, COM add-in registration, and the WPF Addin Installer and Icon Generator tools are Windows-only and cannot build or execute on macOS.

## Decision

Treat solidworks-api as a Windows-only codebase for build and runtime verification, with a recorded demoRun.none opt-out and empty automated test commands in AgentDocumentation/GuardChecks.json.

## Alternatives considered

Attempting cross-platform builds or stubbing a macOS demo runner.

## Consequences

Mac-side work is limited to documentation, static checks, and code preparation; real builds and SolidWorks runtime checks must run on Windows.
