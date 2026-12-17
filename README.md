# Collaborative UAV review in Unity

Unity headset prototype for two-user UAV shape and component-layout review. The team integrates an external generative-design component; it is not developing that component itself.

## Drone controls and simulator review

This branch builds on the 8 December merge of [PR #1](https://github.com/Zhuzili-lys/Capstone_Multiplayer/pull/1) at `67f5e3a`. It adds thumbstick rotation, local controller detection and an editor-only simulator setup. The team still needs to confirm any work held outside GitHub.

### Try the changes

1. From a clean clone, run `git fetch origin` and `git switch nicholas/drone-controls-simulator`. Keep your own work on a separate feature branch.
2. Open `Assets/Scenes/DroneRoom.unity` in Unity **6000.6.7f1**. Press Play and focus the Game view. Stay offline for this check.
3. Tap **L** or **J** to rotate 45°. Press **3** to change axis. Tap **2** to separate the parts and again to reassemble them.
4. Follow the [simulator walkthrough](docs/local-simulator-progress-20261208.md) for selection, visibility and automated checks. Record the commit, device and results in the [test record](docs/test-record.md).

### Evidence and limits

The [9 December follow-up](docs/local-simulator-followup-20261209.md) records 12 passing automated simulator checks and separate manual observations. The [Android build record](docs/android-integration-verification-20261208.json) covers a previous local working copy with additional settings. This branch still needs a clean Unity build, Quest tests and a two-user session.

The [legacy LFS issue](docs/lfs-repair-handover.md) affects 279 existing assets. This branch leaves their contents and storage unchanged. Avoid staging unrelated binary changes. Review the [team workflow](CONTRIBUTING.md) before editing shared scenes or prefabs.

### Project context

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
