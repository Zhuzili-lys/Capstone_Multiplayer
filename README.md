# Collaborative UAV review in Unity

Unity headset prototype for two-user UAV shape and component-layout review. The team integrates an external generative-design component; it is not developing that component itself.

## Current baseline

**Review-branch boundary (29 November):** this branch contains project documentation and workflow/checking tools. The LFS repair was validated separately on a local integration branch, but is not included here: GitHub rejected new LFS uploads to the public fork. A maintainer must publish that repair from the upstream repository. See [the repair handover](docs/lfs-repair-handover.md).

- Candidate source baseline: `414958f6f14767f2504a58b15b6c543fe6d8e851`, published 12 November 2026; remote checked again on 28 November.
- Editor: **Unity 6000.6.7f1**, from `ProjectSettings/ProjectVersion.txt`.
- Scene: `Assets/Scenes/DroneRoom.unity`.
- Network stack includes Netcode for GameObjects and Unity multiplayer services. **The active authority/session mode must be verified before ownership behaviour is accepted.**
- Four UAV scripts contain network code. This is source evidence, not proof of successful two-headset operation.
- Passthrough and import-menu work reported in the 27 November team messages has not been identified in this baseline.
- The newest work on all four members' computers is not yet reconciled. This candidate must not be labelled the final integrated build.

## Start here

1. Follow [CONTRIBUTING.md](CONTRIBUTING.md) to make a full clone with LFS assets and open the pinned editor.
2. Run `python tools/check_project.py --output readiness.json` using Python 3. A readiness failure is actionable; a pass is not a Unity compilation or headset test.
3. Follow the [integration procedure](docs/integration-and-generative-interface.md), record results using the [test record](docs/test-record.md), then open a pull request.

## Project material

- [Project motivation, scope, objectives and consolidated feedback](docs/project-definition.md)
- [Master success-criteria matrix](docs/success-criteria.md) — generated from [structured criteria](docs/success-criteria.json)
- [Generative interface and integrated-build procedure](docs/integration-and-generative-interface.md)
- [Completion status and requests](docs/completion-status.md)
- [Build-readiness evidence](docs/build-readiness.md) and [local project inventory](docs/local-project-inventory.md)

The Android profile is at `Assets/Settings/Build Profiles/Android.asset`. A local baseline APK was built and verified on 30 November; see the build evidence for its checksum, generated-settings boundary and untested hardware/network behaviour. This is not yet the combined work of all four members.

`HANDOFF.md` is an older handover and contains stale implementation descriptions. For example, its offline-only script description predates the network conversion. Use the current source, the pinned editor and measured test evidence; reconcile outstanding authority and event-binding details during integration.
