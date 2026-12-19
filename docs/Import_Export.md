# GLB import and export for DroneRoom

This prefab imports one local GLB, positions it and saves the visible model hierarchy. Each player has an independent local model and file path. The local menu does not change network ownership or replace the shared Drone object.

## Check the integrated scene

1. Open the team project in **Unity 6000.6.7f1**. Let Package Manager finish. Git must be on the editor's PATH to fetch Simple File Browser.
2. Open DroneRoom. The scene already has one **Assets/MRUAVImportExport/ImportExport.prefab** instance at its root. Do not add another. The existing multiplayer rig and network managers remain in place.
3. The root binds the active camera tagged `MainCamera`. For a custom rig, assign **Local Camera** to the local XR camera. The menu follows its pose at 0.7 m.
4. Under **PlacementManager**, the two anchor fields can stay empty for the standard `Left Controller` and `Right Controller` under the camera offset. For different names, assign **Left Plane Origin** and **Right Ray Origin** explicitly. The placement fallback is camera-relative.
5. Check the active EventSystem uses an **XR UI Input Module** with XR and mouse input enabled for the intended devices. The prefab supplies a runtime EventSystem only if none is active. Avoid adding another UI module to an existing EventSystem.
6. Both scenes inherit **U** from the shared prefab. If an older scene overrides Menu Key on MenuController, revert only that field. Close the file picker and leave text fields before testing. Look for **[ImportExport] U pressed** in the Editor Console. The drone selector also reads trigger presses. To avoid selecting a part, point away from the drone when opening the menu or confirming placement.

## Controls and acceptance checks

| Task | Desktop | Quest |
| --- | --- | --- |
| Toggle the menu | Focus Game and press **U** | Hold both index triggers above 80% for 3 seconds |
| Import | Select **Import 3D Model** and choose a GLB | Use the controller ray to select a GLB |
| Place | Adjust distance with the wheel and double-click | Aim the right-hand ray at the plane defined by the left hand and double-press one trigger |
| Save | First **Save** asks for a destination. Later saves replace the previously exported file. | Same flow in the headset picker |
| Save As | Select a separate GLB destination | Select a separate GLB destination |

For the first test use a disposable, uncompressed mesh and a new output path. Cancel the first save and check that the menu returns. Save as A, change the scale of **ImportedModel** and press **Save**. Save as B and reload B in a fresh Play session. Check scale, materials and mesh count. The importer accepts one successful load per session. Saving requires an active MeshFilter and an enabled MeshRenderer. Test textured, compressed and skinned assets separately.

The import source never becomes the automatic save destination. Selecting an existing file explicitly can overwrite it. The saved path lasts for the current session. Check the Console or device log for save messages. On Quest, test the app files location first. Document-provider paths depend on the device's available file providers.

## Dependencies and layout

The baseline is [Capstone_Multiplayer at ea7bfd1](https://github.com/Zhuzili-lys/Capstone_Multiplayer/tree/ea7bfd152a21a070c786790b67c8910c446e3c84). The manifest adds glTFast 6.21.0, Draco 5.6.0 and [Simple File Browser 1.7.8](https://github.com/yasirkula/UnitySimpleFileBrowser/tree/b9a2798fa5dbe92815dd6c9cb69e5c1ed69fff66). The Git revision is pinned. The team versions of Input System, XR Interaction Toolkit and networking packages are retained.

- `Assets/MRUAVImportExport/Scripts` contains the importer, placement and menu controls in the `MRUAV.Importing` namespace. The importer filename now matches `RuntimeModelImporter` and retains its original script GUID.
- `Assets/Export` contains `ExportManager` and its `ModelExport` assembly definition.
- `Assets/MRUAVImportExport` contains the wired menu prefab and local rig binding. The prefab references the glTFast export shader variant collection and URP import shaders. Check representative materials on device because shader stripping depends on build settings.

## Integration checks

In the combined local DroneRoom scene, Unity 6000.6.7f1 Play Mode showed and hid the menu with U. The standalone SampleScene test also covered import, save, save as and reloading a GLB. Test controller placement and file handling on Quest and verify the multiplayer flow in this branch before merging.
