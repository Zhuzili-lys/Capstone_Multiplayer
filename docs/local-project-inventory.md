# Local project inventory — 29 November 2026

This inventory covers five project copies on Nicholas's computer. It cannot identify newer work on the other members' computers. No existing project was overwritten or merged.

| Local copy | Editor | XR Interaction Toolkit | Netcode for GameObjects | Four named UAV scripts |
|---|---|---|---|---|
| UAV_VR_SingleUser_Prototype | 6000.3.25f1 | 3.5.1 | Not in manifest | All four present; offline implementations; differ from shared source |
| VR Multiplayer Template | 6000.3.25f1 | 3.5.1 | 2.13.2 | None found under the four expected filenames |
| VR Room Project-Mustafa | 6000.3.25f1 | 3.3.2 | Not in manifest | None found under the four expected filenames |
| Single User Backup | 6000.3.25f1 | 3.5.1 | Not in manifest | None found under the four expected filenames |
| VR_Room_Backup_2026-11-12_Before_AllFeatures | 6000.3.25f1 | 3.5.1 | Not in manifest | ParametricDrone, DronePartSelector and ExplodedView present; differ from shared source |
| Shared repository candidate | 6000.6.7f1 | 3.6.1 | 2.13.3 | All four present with NetworkBehaviour implementations |

The four filenames checked were `ParametricDrone.cs`, `DroneRotator.cs`, `DronePartSelector.cs` and `ExplodedView.cs`. Absence under these names does not prove that a copy has no useful features or differently named scripts. Editor/package versions came from each project's configuration, and script comparisons normalised text decoding/newlines. Differences do not prove which implementation is correct or newer.

## Integration consequence

Use the shared repository as a candidate to reproduce, not a proven latest build. Do not replace its networking scripts or package configuration wholesale with the older single-user project. Compare any unique local features individually and retain their `.meta` identity where appropriate. Request Yusheng's latest unpushed changes and Yicheng's passthrough/import work before declaring the combined project complete.
