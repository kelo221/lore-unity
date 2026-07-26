# Changelog

## 0.3.2 - 2026-07-26

- Added explicit per-profile Lore broker and account binding without storing
  credentials in Unity settings.
- Required account selection when multiple cached users share a broker and set
  the selected user identity on all repository and authentication SDK calls.
- Changed normal sign-out to remove only the selected account and added a
  separate confirmed broker-wide sign-out action.
- Restricted server and browser-login URL schemes, pinned confirmed login
  hosts, and allowed plain HTTP only for loopback development.
- Replaced free-form external-token types with fixed internal kinds and redacted
  tokens, bearer values, JWTs, and sensitive URL parameters from errors.

## 0.3.1 - 2026-07-26

- Separated Lore server reachability, cached authentication, and repository
  authorization into explicit connection states.
- Added structured Lore FFI error codes, correlation IDs, and actionable
  server, broker, sign-in, and repository-access messages.
- Fixed logout to remove credentials for the discovered broker auth URL and
  verify that no broker identities remain.
- Added an internal external-token login seam for protected-server and CI
  testing without adding token fields to the Editor UI or preferences.
- Kept external tokens out of package settings, UI state, exceptions, and
  progress reporting.

## 0.3.0 - 2026-07-26

- Redesigned the management window with a GitHub Desktop-inspired adaptive
  shell, project toolbar, workflow rail, and compact docked layout.
- Bound the window to the open Unity project or nearest Lore-managed parent.
- Added SDK-backed project repository creation and removed external repository
  selection and recent-path preferences.
- Added per-file staging toggles, mixed Stage All state, persistent commit
  summary/description, and staged-count commit actions.
- Added a virtualized colored unified-diff renderer shared by Changes and
  History.
- Restyled branches, comparison/merge, locks, and connections while preserving
  operation-session and immutable merge-plan safety.

## 0.2.2 - 2026-07-26

- Fixed operation completion releasing a replacement window session manager
  after UI reconstruction.
- Suppressed results and progress from sessions owned by an earlier UI rebuild.
- Required source and target branch heads to remain stable while generating a
  reviewed comparison.
- Added UI reconstruction and comparison race regression tests.

## 0.2.1 - 2026-07-26

- Fixed mutation UI locks becoming orphaned after overlapping reads.
- Added serialized operation sessions with cancellation-aware stale result and
  progress suppression.
- Disabled repository and tab navigation while a mutation is pending or active.
- Bound merge execution to an immutable reviewed source/target/head plan.
- Revalidated both branch heads and the current target immediately before merge.
- Added operation race, window close, stale progress, selector invalidation,
  and changed-branch-head regression tests.

## 0.2.0 - 2026-07-26

- Added **Window > Version Control > Lore**, an Editor-only UI Toolkit window.
- Added changes, staging, commits, sync/push, branches, history, locks,
  connections, repository listing/cloning, and Compare & Merge workflows.
- Added per-user server profiles without credential storage.
- Serialized repository mutations, suppressed stale async results, and shut
  Lore down before Unity assembly reload.
- Added unit coverage for model mapping, settings, errors, stale operations,
  mutation serialization, and window reconstruction.

## 0.1.0 - 2026-07-26

- Initial Editor-only Unity package.
- Generated from LoreVcs 0.8.5 and lore-dotnet commit
  `cf220041a88fbe921c7bff34f40225b6a968e133`.
- Added Windows x64 and Linux x64 native Editor plugins.
