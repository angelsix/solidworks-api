# 0003 Dependency audit baselines for SolidWorks host constraints and legacy tooling

Status: Accepted
Date: 2026-12-07

## Context

sldworks.exe ignores add-in binding redirects and SolidDna's AssemblyResolve matches exact versions, so forcing Newtonsoft.Json 13.x breaks Dna.Framework's Microsoft.Extensions.Configuration.Json 2.0.0 dependency. Older consumers also reference AngelSix.SolidDna 1.0.1.8 (System.Net.Http 4.3.3), and two legacy utilities target net46 and net452.

## Decision

Baseline the Newtonsoft.Json (GHSA-5crp-9r3c-p9vr), System.Net.Http (GHSA-7jgj-8wvc-jh57), and net46/net452 EOL advisories in AgentDocumentation/DepsBaseline.json until Apr/May 2027, to be resolved together with a version-tolerant resolver in the next SolidDna release on Windows.

## Alternatives considered

Forcing package upgrades without Windows verification, which breaks JSON configuration loading inside SolidWorks.

## Consequences

Pre-push dependency audits stay clean for un-baselined regressions while deferring breaking host-dependent upgrades until the next Windows SolidDna release.
