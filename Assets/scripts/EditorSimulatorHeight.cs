using UnityEngine;
#if UNITY_EDITOR
using Unity.XR.CoreUtils;
using UnityEngine.InputSystem;
using UnityEngine.XR;
#endif

/// <summary>
/// Editor-only workaround for XRI 3.5.1 restoring uninitialised simulation offsets
/// when no XR input subsystem is running. Attach to the EditorOnly simulator root.
/// Does not change headset tracking or saved rig transforms.
/// </summary>
[DefaultExecutionOrder(100)]
public class EditorSimulatorHeight : MonoBehaviour
{
#if UNITY_EDITOR
    XROrigin rig;
    Vector3 originalOffset;
    float originalHeight;

    void Awake()
    {
        rig = Camera.main != null ? Camera.main.GetComponentInParent<XROrigin>() : null;
        if (rig == null || rig.CameraFloorOffsetObject == null) return;
        originalOffset = rig.CameraFloorOffsetObject.transform.localPosition;
        originalHeight = rig.CameraYOffset;
    }

    void Start()
    {
        if (rig == null || rig.CameraFloorOffsetObject == null) return;
        var subsystems = new System.Collections.Generic.List<XRInputSubsystem>();
        SubsystemManager.GetSubsystems(subsystems);
        if (subsystems.Exists(s => s.running)) return;
        bool simulatedHead = false;
        foreach (var device in InputSystem.devices)
            if (device.layout == "XRSimulatedHMD") simulatedHead = true;
        if (!simulatedHead) return;
        rig.CameraYOffset = originalHeight;
        rig.CameraFloorOffsetObject.transform.localPosition = originalOffset;
        Debug.Log($"Editor simulator restored camera offset {originalOffset}; no headset tracking changed.");
    }
#endif
}
