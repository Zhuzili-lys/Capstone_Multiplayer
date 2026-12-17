using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Right thumbstick left/right: one -/+45-degree world-axis step per flick.
/// Right thumbstick click: cycle the shared axis Y -> X -> Z. Grip is reserved for grabbing.
/// Ports the input mapping and visible-centre pivot from Mustafa's v02 handoff.
/// Keeps this component's GUID, owner-directed RPCs and shared axis. Pose replication
/// remains the responsibility of the existing network transform.
/// </summary>
public class DroneRotator : NetworkBehaviour
{
    [Header("Rotation")]
    [Tooltip("Degrees turned per thumbstick flick.")]
    public float stepDegrees = 45f;
    [Tooltip("Axis used first, before the button cycles through the others.")]
    public Axis startAxis = Axis.Y;

    [Header("Input: right thumbstick (grip remains grab)")]
    [Range(0.01f, 1f)] public float pushThreshold = 0.7f;
    [Range(0f, 0.99f)] public float releaseThreshold = 0.3f;

    InputAction stickAction;
    InputAction axisClickAction;
    bool stickReady;

    public enum Axis { Y, X, Z }

    // Order the axis cycles through on a stick click.
    static readonly Axis[] CycleOrder = { Axis.Y, Axis.X, Axis.Z };

    Axis currentAxis;

    /// <summary>Shared rotation axis. Written by the drone's owner, read by everyone.</summary>
    readonly NetworkVariable<Axis> m_CurrentAxis = new NetworkVariable<Axis>(
        Axis.Y, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    void OnEnable()
    {
        stickAction = new InputAction("Rotate Drone Stick", InputActionType.Value,
            "<XRController>{RightHand}/{Primary2DAxis}");
        axisClickAction = new InputAction("Cycle Drone Axis", InputActionType.Button,
            "<XRController>{RightHand}/{Primary2DAxisClick}");
        stickAction.Enable();
        axisClickAction.Enable();
        stickReady = true;
        currentAxis = IsSpawned ? m_CurrentAxis.Value : startAxis;
    }

    void OnDisable()
    {
        stickAction?.Dispose();
        axisClickAction?.Dispose();
        stickAction = null;
        axisClickAction = null;
        stickReady = false;
    }

    void OnValidate()
    {
        pushThreshold = Mathf.Clamp(pushThreshold, 0.01f, 1f);
        releaseThreshold = Mathf.Clamp(releaseThreshold, 0f, pushThreshold - 0.01f);
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        m_CurrentAxis.OnValueChanged += OnAxisChanged;

        if (IsOwner) m_CurrentAxis.Value = startAxis;    // publish the Inspector value
        else currentAxis = m_CurrentAxis.Value;          // catch up with the shared value
    }

    public override void OnNetworkDespawn()
    {
        m_CurrentAxis.OnValueChanged -= OnAxisChanged;
        base.OnNetworkDespawn();
    }

    void OnAxisChanged(Axis previous, Axis current) => currentAxis = current;

    void Update()
    {
        if (axisClickAction.WasPressedThisFrame()) CycleAxis();
        int direction = ConsumeStick(stickAction.ReadValue<Vector2>().x);
        if (direction != 0) RequestStep(direction);
    }

    // Hysteresis: holding or changing direction without recentering cannot repeat a step.
    int ConsumeStick(float horizontal)
    {
        if (Mathf.Abs(horizontal) <= releaseThreshold) stickReady = true;
        if (!stickReady || Mathf.Abs(horizontal) < pushThreshold) return 0;
        stickReady = false;
        return horizontal > 0f ? 1 : -1;
    }

    /// <summary>Positive step, retained for existing Unity UI event bindings.</summary>
    public void Rotate() => RequestStep(1);

    /// <summary>Negative step, also available for UI/testing.</summary>
    public void RotateReverse() => RequestStep(-1);

    void RequestStep(int direction)
    {
        if (!IsSpawned || IsOwner) RotateLocal(direction);
        else RequestRotateRpc(direction);
    }

    [Rpc(SendTo.Owner)]
    void RequestRotateRpc(int direction)
    {
        if (direction == 1 || direction == -1) RotateLocal(direction);
    }

    void RotateLocal(int direction)
    {
        Vector3 localAxis;
        switch (currentAxis)
        {
            case Axis.X: localAxis = Vector3.right;   break;
            case Axis.Z: localAxis = Vector3.forward; break;
            default:     localAxis = Vector3.up;      break;   // Y
        }

        // Match the supplied v02 controls: world axes through the visible model centre.
        // The configured handoff uses instantaneous steps (turnTime = 0).
        transform.RotateAround(Centre(), localAxis, direction * stepDegrees);
        Debug.Log($"Rotated {direction * stepDegrees} deg about {currentAxis}");
    }

    /// <summary>Advance to the next rotation axis. Also callable from a UI button.</summary>
    public void CycleAxis()
    {
        if (!IsSpawned || IsOwner) CycleAxisLocal();
        else RequestCycleAxisRpc();
    }

    [Rpc(SendTo.Owner)]
    void RequestCycleAxisRpc() => CycleAxisLocal();

    void CycleAxisLocal()
    {
        int i = System.Array.IndexOf(CycleOrder, currentAxis);
        Axis next = CycleOrder[(i + 1) % CycleOrder.Length];

        if (!IsSpawned) currentAxis = next;              // no network running
        else m_CurrentAxis.Value = next;                 // owner publishes; OnAxisChanged updates locally too

        Debug.Log($"Rotation axis: {next}");
    }

    /// <summary>World-space centre of the whole model, used as the pivot.</summary>
    Vector3 Centre()
    {
        bool found = false;
        Bounds bounds = new Bounds(transform.position, Vector3.zero);
        foreach (var renderer in GetComponentsInChildren<Renderer>())
        {
            if (!renderer.enabled) continue;
            if (!found) { bounds = renderer.bounds; found = true; }
            else bounds.Encapsulate(renderer.bounds);
        }
        return found ? bounds.center : transform.position;
    }
}
