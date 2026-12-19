# Quest passthrough for DroneRoom

**Entry point** — `Assets/MRUAVPassthrough/QuestPassthrough.prefab`

This module uses the local Quest camera and the existing OpenXR loader. It makes no network calls, creates no extra player rig and does not read or save raw camera frames.

## Check the integrated scene

1. Open the project with **Unity 6000.6.7f1** and let the packages resolve. Use the team Android build profile.
2. Open `Assets/Scenes/DroneRoom.unity`. There is already one **QuestPassthrough.prefab** instance at the root. Do not add another. Leave its **AR Session** child inactive. The script starts it on Android when it finds no active ARSession. An existing session takes precedence. XR Plug-in Management retains control of the rig's input subsystem.
3. Keep **Local Camera** empty for a local XR camera tagged `MainCamera`. If the rig uses a different tag, assign its local camera explicitly. The script finds or adds an ARCameraManager at runtime.
4. In **Project Settings → XR Plug-in Management → OpenXR → Android**, verify **Meta Quest Support**, **Meta Quest: Session** and **Meta Quest: Camera (Passthrough)**. Check Project Validation before building. Leave the separate Android XR camera provider off for this Quest workflow.
5. Verify the existing rig and multiplayer connections before testing the passthrough fallback and the restoration of the virtual room.

## What changes on device

The prefab waits for the headset extension and Meta camera subsystem. While active it sets the local camera background to transparent solid color and disables camera HDR and URP post-processing. With **Hide Drone Room Surfaces** enabled, it hides only the MeshRenderers of the floor and five wall objects directly under `Environment` in `DroneRoom`. Their colliders remain active. **Extra Surfaces** accepts other explicitly chosen renderers. Disabling the component restores camera settings and the previously visible renderers.

The XR setting update adds three existing records to the Android feature list. It targets Meta OpenXR lifecycle, session and camera. The baseline's Meta Quest support and controller profiles remain in place. The host repository supplies the existing XR settings asset's metadata. The module adds `com.unity.xr.meta-openxr` 2.7.0 to the [team baseline](https://github.com/Zhuzili-lys/Capstone_Multiplayer/tree/ea7bfd152a21a070c786790b67c8910c446e3c84). It preserves the team versions of OpenXR, AR Foundation and multiplayer services.

## Verify on Quest

- Desktop Play should retain the virtual room. Passthrough activation is limited to an Android player.
- Start a fresh build on Quest and check the physical room appears behind the drone and connection UI. Confirm tracking, controller interaction and multiplayer joining.
- Toggle the component off and check that the virtual room returns. Test suspend and resume on the intended device.
- If the view stays opaque, check Android OpenXR features, whether the camera is local, and any custom renderer or post-processing that writes to alpha. For camera settings see [Unity's Meta passthrough guidance](https://docs.unity3d.com/Packages/com.unity.xr.meta-openxr@2.7/manual/features/camera.html) and [graphics setup](https://docs.unity3d.com/Packages/com.unity.xr.meta-openxr@2.7/manual/get-started/graphics-settings.html).

## Integration checks

Check the camera, session and Android OpenXR feature references after the initial package import in Unity 6000.6.7f1. The combined scene was opened in the Editor. Verify the real camera background, room restoration and two-player behaviour on Quest before merging.
