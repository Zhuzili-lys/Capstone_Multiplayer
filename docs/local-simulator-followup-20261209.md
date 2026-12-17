# Simulator follow-up: 9 December 2026

## Manual checks reported by Nicholas

Fresh DroneRoom Play session; keyboard and mouse, no headset.
- Startup view above the floor: screenshot confirmed.
- L: one rotation step, reported as expected.
- Hold L for about two seconds: one step without repeating, reported as expected.
- J: reverse step, reported as expected.
- 3 then L: X-axis tilt, reported as expected.
These are qualitative observations, not measured physical angle accuracy.

## Agent follow-up

Native automated 2 key taps produced no verified visible change; not counted as passes. Restarted Play and ran the existing synthetic keyboard integration checks. All 12 passed. Evidence: local-simulator-checks-20261209.json.

Confirmed in that automated run: camera height 1.36 m, both local controller references, 45-degree Y/X/Z steps, no held-stick repeat, reverse rotation, explode/collapse, selecting Prop_2, hiding one renderer (14 to 13), and restoring all 14.

No code or scene changes were needed. The APK from 8 December was not rebuilt. Unity Cloud access remains unresolved. Physical keyboard checks for Z-axis, explode/collapse and selection/hide/restore remain pending; so do headset, multiplayer, grab/scale and remaining teammate integration tests.
