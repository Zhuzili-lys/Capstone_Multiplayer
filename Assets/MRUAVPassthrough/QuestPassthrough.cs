using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.OpenXR;
#if UNITY_ANDROID || UNITY_EDITOR
using UnityEngine.XR.OpenXR.Features.Meta;
#endif

namespace MRUAV.Passthrough
{
    [DisallowMultipleComponent]
    public sealed class QuestPassthrough : MonoBehaviour
    {
        [Tooltip("Optional. Leave empty to use the active MainCamera on the local XR rig.")]
        [SerializeField] Camera localCamera;
        [Tooltip("An inactive child with an ARSession and ARInputManager. Used only if needed.")]
        [SerializeField] ARSession sessionTemplate;
        [Tooltip("Hide only the six room surfaces in DroneRoom while the camera subsystem runs.")]
        [SerializeField] bool hideDroneRoomSurfaces = true;
        [Tooltip("Optional renderers to hide in addition to the standard DroneRoom walls and floor.")]
        [SerializeField] Renderer[] extraSurfaces = new Renderer[0];

        readonly List<Renderer> hidden = new List<Renderer>();
        ARCameraManager manager;
        Camera view;
        UniversalAdditionalCameraData urpCamera;
        CameraClearFlags oldFlags;
        Color oldColor;
        bool oldHDR, oldPostProcessing;
        bool startedCamera, startedSession, applied;
        void OnEnable()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            StartCoroutine(Activate());
#endif
        }

        IEnumerator Activate()
        {
            // Wait for the existing multiplayer rig and OpenXR loader.
            var deadline = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < deadline)
            {
                view = localCamera ? localCamera : Camera.main;
                if (view && view.isActiveAndEnabled && OpenXRRuntime.IsExtensionEnabled("XR_FB_passthrough"))
                    break;
                yield return null;
            }
            if (!view || !view.isActiveAndEnabled || !OpenXRRuntime.IsExtensionEnabled("XR_FB_passthrough"))
            {
                Debug.LogWarning("Passthrough needs a local XR camera and XR_FB_passthrough. Kept the virtual room.", this);
                yield break;
            }

            var session = FindAnyObjectByType<ARSession>();
            if (session && !session.isActiveAndEnabled)
            {
                Debug.LogWarning("An existing ARSession is disabled. Enable it before using passthrough.", this);
                yield break;
            }
            if (!session)
            {
                if (!sessionTemplate)
                {
                    Debug.LogWarning("Assign the AR Session child on the passthrough prefab.", this);
                    yield break;
                }
                startedSession = true;
                // XR Plug-in Management owns the rig's XRInputSubsystem. Leave the
                // template's input manager disabled so stopping AR cannot stop input.
                sessionTemplate.gameObject.SetActive(true);
            }
            manager = view.GetComponent<ARCameraManager>();
            startedCamera = !manager || !manager.enabled;
            if (!manager) manager = view.gameObject.AddComponent<ARCameraManager>();
            if (startedCamera) manager.enabled = true;
            deadline = Time.realtimeSinceStartup + 15f;
            while (!Running() && Time.realtimeSinceStartup < deadline) yield return null;
            if (!Running())
            {
                Debug.LogWarning("Meta camera subsystem did not start. Check the Android OpenXR feature list.", this);
                Restore();
                yield break;
            }
            oldFlags = view.clearFlags;
            oldColor = view.backgroundColor;
            oldHDR = view.allowHDR;
            urpCamera = view.GetComponent<UniversalAdditionalCameraData>();
            if (urpCamera)
            {
                oldPostProcessing = urpCamera.renderPostProcessing;
                urpCamera.renderPostProcessing = false;
            }
            applied = true;
            view.allowHDR = false;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Color.clear;

            if (hideDroneRoomSurfaces && gameObject.scene.name == "DroneRoom")
            {
                foreach (var root in gameObject.scene.GetRootGameObjects())
                {
                    if (root.name != "Environment") continue;
                    foreach (Transform child in root.transform)
                    {
                        if (child.name == "Floor" || child.name == "Wall" || child.name.StartsWith("Wall ("))
                            Hide(child.GetComponent<MeshRenderer>());
                    }
                }
            }
            foreach (var surface in extraSurfaces) Hide(surface);
            Debug.Log("Quest passthrough camera subsystem is running.", this);
            while (Running()) yield return null;
            Restore();
        }

        bool Running()
        {
#if UNITY_ANDROID || UNITY_EDITOR
            return view && view.isActiveAndEnabled && manager && manager.isActiveAndEnabled &&
                   manager.subsystem is MetaOpenXRCameraSubsystem && manager.subsystem.running;
#else
            return false;
#endif
        }

        void Hide(Renderer surface)
        {
            if (!surface || !surface.enabled) return;
            hidden.Add(surface);
            surface.enabled = false;
        }

        void OnDisable()
        {
            StopAllCoroutines();
            Restore();
        }

        void Restore()
        {
            if (applied && view)
            {
                view.clearFlags = oldFlags;
                view.backgroundColor = oldColor;
                view.allowHDR = oldHDR;
                if (urpCamera) urpCamera.renderPostProcessing = oldPostProcessing;
            }
            foreach (var surface in hidden)
                if (surface) surface.enabled = true;
            hidden.Clear();
            if (startedCamera && manager) manager.enabled = false;
            if (startedSession && sessionTemplate) sessionTemplate.gameObject.SetActive(false);
            startedCamera = startedSession = applied = false;
        }
    }
}
