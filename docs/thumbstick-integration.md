# Thumbstick integration - 7 December 2026

Branch: `nicholas/thumbstick-integration-20261207`.

The existing networked DroneRotator now uses right-thumbstick horizontal flicks for signed 45-degree steps and stick clicks for Y/X/Z axis cycling. Grip is no longer an input to this component. The class and script GUID remain unchanged; owner-directed rotation/axis RPCs and the owner-written axis variable are retained. The configured prefab records push/release thresholds of 0.7/0.3.

The world-axis and visible-renderer centre behaviour matches Mustafa's v02 handoff; steps are instantaneous, matching its prefab's turnTime=0. Public Rotate and CycleAxis methods remain available for UI bindings. RotateReverse adds the negative direction. Runtime-created input actions are disposed when disabled.

The received single-user DroneSnapRotator was not added alongside the networked component. ParametricDrone, DronePartSelector, ExplodedView, NetworkObject and the network-transform components were not replaced. Selector improvements and local-rig binding verification remain separate work.

## Verification

`Tools > Capstone > Run rotation checks` runs local editor regression checks and records `Logs/drone-rotation-checks.json`. It checks hysteresis, signed turns, world-axis rotation, full turns, axis cycling, visible-centre pivot and input lifecycle. A temporary request file in Temp can request one run after reload. Test tolerances are numerical regression checks, not approved project success criteria.

Unity 6000.6.7f1 compilation and Netcode processing succeeded. The user ran the editor checks at 20:19:59 AEDT on 7 December; all 10 checks passed. The recorded result is in `docs/rotation-checks-20261207.json`. The temporary fixture is created and destroyed in the editor; this may mark the open scene dirty, even though no fixture is retained or scene saved. These checks do not validate RPC delivery, authority conflicts, network transform replication, controller hardware or voice access. The editor log still records Vivox credentials and Unity cloud-project access failures (403); the Account API warning originates in Unity AI Toolkit. These service-access issues remain unresolved. Right-stick locomotion bindings and jump/teleport settings still require inspection in the receiving XR rig before a control test.

The 30 November APK predates this change. See the [8 December follow-up](local-simulator-progress-20261208.md) for the subsequent rig changes, simulator tests and Android build.
