# Lore Editor SDK for Unity

Editor-only Unity bindings for [Epic Games Lore](https://github.com/EpicGames/lore).

The package preserves the upstream `LoreVcs` namespaces and fluent API while
isolating all managed and native code from Unity Players.

## Install

In Unity Package Manager, install:

```text
https://github.com/kelo221/lore-unity.git#v0.1.0
```

Code using Lore must live in an Editor-only assembly and reference
`LoreVcs.Unity.Editor`.

## Why generated source instead of LoreVcs.dll?

LoreVcs 0.8.5 targets `net9.0`. Unity 6.7's CoreCLR Technical Preview applies to
standalone desktop Players, while the 6.7 Editor remains Mono. This package
therefore regenerates the upstream bindings as Unity-compatible source and
ships the matching native Editor plugins.

## Update

Run from PowerShell:

```powershell
./Tools/Update-Lore.ps1 -LoreVersion 0.8.5 -LoreDotnetCommit cf220041a88fbe921c7bff34f40225b6a968e133
```

The updater downloads official Lore release artifacts, runs Epic's generator,
updates provenance and verifies that the generated interop still imports
`lorelib`. Commit generated changes only after the CI validation workflow
passes.

## Supported Editor hosts

- Windows x64
- Linux x64

Player builds receive neither the managed bindings nor the native libraries.
