using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace MRUAV.Importing
{
    // Bind to the local player's rig. Do not create another camera or network player.
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(100)]
    public sealed class ImportExportRig : MonoBehaviour
    {
        [SerializeField] ModelPlacement placement;
        [SerializeField] Canvas menu;
        [Tooltip("Optional. Defaults to the active camera tagged MainCamera.")]
        [SerializeField] Camera localCamera;
        [Tooltip("Used only in a scene without an active EventSystem.")]
        [SerializeField] bool supplyEventSystem = true;
        [SerializeField, Min(0.1f)] float menuDistance = 0.7f;

        // Keep the glTFast assets reachable from the build without changing GraphicsSettings.
        [SerializeField, HideInInspector] ShaderVariantCollection exportVariants;
        [SerializeField, HideInInspector] Shader[] importShaders;

        Camera bound;
        float nextBind;
        bool findLeft, findRight;
        GameObject fallbackEvents;

        void Start()
        {
            if (!placement || !menu)
            {
                Debug.LogError("ImportExportRig needs the placement component and menu canvas.", this);
                enabled = false;
                return;
            }
            findLeft = !placement.leftPlaneOrigin;
            findRight = !placement.rightRayOrigin;
            BindRig();
            if (supplyEventSystem && !EventSystem.current && !FindAnyObjectByType<EventSystem>())
            {
                fallbackEvents = new GameObject("Import Export EventSystem");
                fallbackEvents.transform.SetParent(transform, false);
                fallbackEvents.AddComponent<EventSystem>();
                var input = fallbackEvents.AddComponent<XRUIInputModule>();
                input.enableMouseInput = true;
                input.enableXRInput = true;
            }
        }

        void BindRig()
        {
            nextBind = Time.unscaledTime + 1f;
            var camera = localCamera ? localCamera : Camera.main;
            if (!camera || !camera.isActiveAndEnabled) return;
            bound = camera;
            placement.playerCamera = camera.transform;
            menu.worldCamera = camera;
            var offset = camera.transform.parent;
            if (!offset) return;
            // The existing controller transforms coincide with the zero-offset placement
            // anchors in SampleScene. Prefer dedicated anchors when the rig has them.
            if (findLeft)
                placement.leftPlaneOrigin = FindAnchor(offset, "PlacementPlaneOrigin", "Left Controller");
            if (findRight)
                placement.rightRayOrigin = FindAnchor(offset, "PlacementRayOrigin", "Right Controller");
        }

        static Transform FindAnchor(Transform offset, string anchor, string controller)
        {
            Transform fallback = null;
            foreach (var child in offset.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == anchor) return child;
                if (child.name == controller || (!fallback && child.name.StartsWith(controller + " (")))
                    fallback = child;
            }
            return fallback;
        }

        void LateUpdate()
        {
            if ((!bound || !bound.isActiveAndEnabled || !placement.leftPlaneOrigin ||
                 !placement.rightRayOrigin) && Time.unscaledTime >= nextBind)
                BindRig();
            if (fallbackEvents && EventSystem.current && EventSystem.current.gameObject != fallbackEvents)
                fallbackEvents.SetActive(false);
            if (!menu.isActiveAndEnabled || !bound) return;
            var view = bound.transform;
            menu.transform.SetPositionAndRotation(view.position + view.forward * menuDistance, view.rotation);
        }
    }
}
