# Local simulator progress - 8 December 2026

Working project: `Capstone_Multiplayer_audit_20261126`, Unity 6000.6.7f1.
This is local editor integration evidence, not headset or multiplayer acceptance.

## What was done, one step at a time

1. Resumed the paused scene with the temporary Camera Offset Y change. The view stayed above the floor.
2. Stopped Play and inspected the saved rig and runtime state. The saved offset was 1.36144 m; during simulator startup it became zero. XRI 3.5.1's simulation-offset restoration runs at scene load even when no running XR input subsystem exists.
3. Added `EditorSimulatorHeight` on the simulator root. It captures the rig's saved camera offset in Awake and restores it in Start only in the editor, with a simulated HMD and no running XR input subsystem. It does not impose the earlier diagnostic 1.6 m value or modify headset tracking.
4. Marked the simulator root `EditorOnly`. The saved DroneRoom scene includes the simulator for laptop use, and the root is excluded from player builds.
5. Fixed DronePartSelector discovery. It searches the local camera's XR rig, includes initially inactive controllers, and retries every 0.5 seconds. It does not search arbitrary remote avatars. Inactive controller aims do not select parts or draw stale rays.
6. Fixed selector input/ray cleanup on disable and recreation on re-enable. Existing shared hidden-part list and owner RPCs remain in place.
7. Confirmed a fresh Play session starts at camera world height 1.36144 m and binds both local controllers. Turn and Jump are inactive; Teleportation is active because CharacterResetter uses its provider.
8. Ran repeatable input checks through synthetic keyboard events -> XRI simulator -> simulated XR devices -> drone input actions. See `local-simulator-checks-20261208.json` for measured outcomes. Numeric angular tolerance is a regression-test tolerance, not an agreed project success criterion.
9. All 12 checks passed, including selecting Prop_2, hiding it (14 visible renderers became 13), and restoring all 14 with the other controller pointing away.
10. Built `Builds/Capstone-integration-20261208.apk` with Unity 6000.6.7f1. Build succeeded with 0 errors and 464 warnings in 15 minutes 37 seconds. The APK is 89,998,180 bytes; the larger BuildReport totalSize is not the APK file size. ARM64, minimum Android API 34, target API 36. Signature v2 and ZIP CRC verification passed on 9 December. SHA-256 and size are recorded in `android-integration-verification-20261208.json`.

## Repeating the laptop checks

1. Open `Assets/Scenes/DroneRoom.unity` and press Play. Do not select Join Online for this test.
2. Keep the Game view focused. The mouse aims the right controller in the simulator's default point-and-click mode.
3. Press L / J for positive / negative right-stick flicks. Release between steps. Holding should produce only one 45-degree step.
4. Press 3 to cycle rotation axis Y -> X -> Z -> Y.
5. Press 2 to explode, then release and press 2 again to collapse.
6. Aim at a part and press T to select it. Press 1 while pointing at the model to hide the selected part. Point away from the model and press 1 to show all parts.
7. Shift applies controller-button inputs to the left hand. Y opens the simulator help overlay.
8. For automated checks, use a fresh Play session with the default left ray hitting the model and the right ray pointing away, then choose Tools > Capstone > Run local simulator smoke checks. The test injects keyboard state, so do not type while it runs. Results are written to `Logs/local-simulator-smoke.json` after about 20 seconds.
9. Stop Play when finished. Runtime geometry and temporary test pose changes are not scene edits.

The native automation key taps did not reliably reach the simulator. The recorded automated input results use Input System keyboard events; they are not evidence of physical keyboard handling or Quest controller handling.

## Still pending

- Unity Cloud project access remains unavailable; Yusheng has been asked to grant/check access. Do not replace the project's cloud link just to hide the error.
- No online multiplayer, ownership conflict, late-join, voice or physical remote tests were performed.
- The new APK has not been installed or tested on a Quest. It is a local integration candidate, not a release or proof of multiplayer function.
- Grab/scale and passthrough/import integration remain unverified.
- The latest generative-team interface and remaining teammate handoffs are still needed.
- Success-criteria target justification and team agreement remain pending as requested.

## Recovery and scope

The original run used local render and project settings. Its APK predates this review branch. The team can repeat the checks above without the original local backups. No APK or local backups are included here.
