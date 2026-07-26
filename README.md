# Lore Editor SDK for Unity

Editor-only Unity bindings and management tools for
[Epic Games Lore](https://github.com/EpicGames/lore).

The package preserves the upstream `LoreVcs` namespaces and fluent API while
isolating all managed and native code from Unity Players.

> [!WARNING]
> This package is **Preview/Experimental**. Lore is a pre-stable 0.x project;
> use controlled projects, keep backups, and validate recovery workflows before
> relying on it for production content.

## Install

In Unity Package Manager, install:

```text
https://github.com/kelo221/lore-unity.git#v0.3.2
```

Code using Lore must live in an Editor-only assembly and reference
`LoreVcs.Unity.Editor`.

## Lore Management Window

Open **Window > Version Control > Lore** for the daily Lore workflow:

- manage the open Unity project or its nearest Lore-managed parent;
- create a Lore repository for an uninitialized Unity project through the SDK;
- inspect colored unified diffs, stage from the file list, commit, sync, and push;
- create, switch, archive, push, compare, and merge branches;
- browse revision history and revision diffs;
- acquire, inspect, and release file locks;
- keep named per-user server profiles, authenticate in a browser, list remote
  repositories, and clone working trees.

Lore currently exposes no pull-request or code-review API. The package uses
**Compare & Merge** and does not create incompatible pseudo-PR metadata. See
Lore's [review tooling roadmap](https://epicgames.github.io/lore/roadmap/#web-client-and-code-review-tools).

Profiles store only their name, endpoint, selected account ID, broker endpoint,
and confirmed browser-login host in `EditorPrefs`. Credentials stay in Lore's
credential store. Account selection fails closed when multiple users share a
broker, normal sign-out is account-specific, and broker-wide sign-out is a
separate confirmed action. The window never invokes the Lore CLI, changes server
configuration, or manages the `loreserver` process.

The window intentionally has no arbitrary repository selector. Clone operations
create another working tree, but the window always remains scoped to the Unity
project currently open in the Editor.

The UI assembly, `LoreVcs.Unity.Editor.UI`, auto-loads in the Editor and
references the engine-free `LoreVcs.Unity.Editor` binding assembly. Neither is
available to Player assemblies.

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
