using UnityEngine;
using UnityEngine.XR;
using UnityEngine.InputSystem;

namespace MRUAV.Importing
{
    public class ModelPlacement : MonoBehaviour
    {
        [Header("Placement References")]
        public Transform leftPlaneOrigin;
        public Transform rightRayOrigin;
        public Transform playerCamera;
        public GameObject mainMenu;

        [Header("Platform Settings")]
        public bool forcePCMode = false;

        [Header("Placement Settings")]
        public float minDistance = 0.3f;
        public float maxDistance = 5f;
        public float defaultDistance = 1.5f;
        public float positionSmoothing = 15f;

        [Header("PC Settings")]
        public float scrollSensitivity = 0.2f;

        [Header("Confirmation Settings")]
        public float doubleClickInterval = 0.35f;
        public float triggerThreshold = 0.8f;

        private Transform currentModel;

        private bool isPlacing;
        private bool readyToPlace;
        private bool hasValidPosition;

        private float pcDistance;

        private bool lastLeftPressed;
        private bool lastRightPressed;
        private bool lastMousePressed;

        private float lastLeftClick = -100f;
        private float lastRightClick = -100f;
        private float lastMouseClick = -100f;

        public bool IsPlacing => isPlacing;

        public void BeginPlacement(Transform model)
        {
            if (model == null || playerCamera == null)
            {
                Debug.LogError("Placement reference missing.");
                return;
            }

            currentModel = model;

            pcDistance = Mathf.Clamp(
                defaultDistance, minDistance, maxDistance
            );

            currentModel.position =
                playerCamera.position +
                playerCamera.forward * pcDistance;

            isPlacing = true;
            readyToPlace = false;
            hasValidPosition = false;

            lastLeftPressed = false;
            lastRightPressed = false;
            lastMousePressed = false;

            lastLeftClick = -100f;
            lastRightClick = -100f;
            lastMouseClick = -100f;

            if (mainMenu != null)
                mainMenu.SetActive(false);

            Debug.Log("Conductor Placement Started");
        }

        void LateUpdate()
        {
            if (!isPlacing || currentModel == null || playerCamera == null)
                return;

            Vector3 targetPosition = currentModel.position;

            bool useXR =
                !forcePCMode && leftPlaneOrigin && rightRayOrigin && IsHeadsetTracked();

            bool valid;

            if (useXR)
            {
                valid = TryGetConductorPosition(
                    out targetPosition
                );
            }
            else
            {
                targetPosition = GetPCPosition();
                valid = true;
            }

            if (valid)
            {
                if (!hasValidPosition)
                {
                    currentModel.position = targetPosition;
                }
                else
                {
                    float smoothFactor =
                        1f - Mathf.Exp(
                            -positionSmoothing *
                            Time.unscaledDeltaTime
                        );

                    currentModel.position = Vector3.Lerp(
                        currentModel.position,
                        targetPosition,
                        smoothFactor
                    );
                }

                hasValidPosition = true;
            }

            CheckPlacementInput(valid);
        }

        bool TryGetConductorPosition(out Vector3 position)
        {
            position = currentModel.position;

            if (leftPlaneOrigin == null ||
                rightRayOrigin == null)
                return false;

            if (!IsTracked(XRNode.LeftHand) ||
                !IsTracked(XRNode.RightHand))
                return false;

            // Horizontal direction of the left controller.
            // Pitch and roll are ignored.
            Vector3 leftForward = Vector3.ProjectOnPlane(
                leftPlaneOrigin.forward,
                Vector3.up
            );

            if (leftForward.sqrMagnitude < 0.0001f)
                return false;

            leftForward.Normalize();

            // Create a vertical plane controlled by left yaw.
            Vector3 planeNormal = Vector3.Cross(
                Vector3.up,
                leftForward
            ).normalized;

            Plane plane = new Plane(
                planeNormal,
                leftPlaneOrigin.position
            );

            // Right controller aiming ray.
            Ray ray = new Ray(
                rightRayOrigin.position,
                rightRayOrigin.forward
            );

            // Reject nearly parallel intersections.
            float denominator = Mathf.Abs(
                Vector3.Dot(
                    planeNormal,
                    ray.direction
                )
            );

            if (denominator < 0.05f)
                return false;

            if (!plane.Raycast(ray, out float distance))
                return false;

            if (distance < minDistance ||
                distance > maxDistance)
                return false;

            position = ray.GetPoint(distance);

            return true;
        }

        Vector3 GetPCPosition()
        {
            if (Mouse.current != null)
            {
                float scroll =
                    Mouse.current.scroll.ReadValue().y;

                if (scroll != 0f)
                    pcDistance += Mathf.Sign(scroll) * scrollSensitivity;

                pcDistance = Mathf.Clamp(
                    pcDistance,
                    minDistance,
                    maxDistance
                );
            }

            return playerCamera.position +
                   playerCamera.forward * pcDistance;
        }

        bool IsHeadsetTracked()
        {
            return IsTracked(XRNode.Head);
        }

        bool IsTracked(XRNode node)
        {
            var device =
                UnityEngine.XR.InputDevices
                    .GetDeviceAtXRNode(node);

            return device.isValid &&
                device.TryGetFeatureValue(
                    UnityEngine.XR.CommonUsages.isTracked,
                    out bool tracked
                ) && tracked;
        }

        bool GetTrigger(XRNode node)
        {
            var device =
                UnityEngine.XR.InputDevices
                    .GetDeviceAtXRNode(node);

            return device.TryGetFeatureValue(
                UnityEngine.XR.CommonUsages.trigger,
                out float value
            ) && value >= triggerThreshold;
        }

        void CheckPlacementInput(bool validPosition)
        {
            bool leftPressed = GetTrigger(XRNode.LeftHand);
            bool rightPressed = GetTrigger(XRNode.RightHand);

            bool mousePressed =
                Mouse.current != null &&
                Mouse.current.leftButton.isPressed;

            // Prevent the import confirmation click
            // from also confirming placement.
            if (!readyToPlace)
            {
                if (!leftPressed &&
                    !rightPressed &&
                    !mousePressed)
                {
                    readyToPlace = true;
                }

                lastLeftPressed = leftPressed;
                lastRightPressed = rightPressed;
                lastMousePressed = mousePressed;

                return;
            }

            bool leftDouble = DetectDoubleClick(
                leftPressed,
                ref lastLeftPressed,
                ref lastLeftClick
            );

            bool rightDouble = DetectDoubleClick(
                rightPressed,
                ref lastRightPressed,
                ref lastRightClick
            );

            bool mouseDouble = DetectDoubleClick(
                mousePressed,
                ref lastMousePressed,
                ref lastMouseClick
            );

            if (!validPosition)
            {
                lastLeftClick = -100f;
                lastRightClick = -100f;
                lastMouseClick = -100f;
                return;
            }

            if (leftDouble || rightDouble || mouseDouble)
            {
                ConfirmPlacement();
            }
        }

        bool DetectDoubleClick(
            bool pressed,
            ref bool lastPressed,
            ref float lastClickTime)
        {
            bool doubleClicked = false;

            if (pressed && !lastPressed)
            {
                float now = Time.unscaledTime;

                if (now - lastClickTime <= doubleClickInterval)
                {
                    doubleClicked = true;
                    lastClickTime = -100f;
                }
                else
                {
                    lastClickTime = now;
                }
            }

            lastPressed = pressed;

            return doubleClicked;
        }

        void ConfirmPlacement()
        {
            if (currentModel == null)
                return;

            isPlacing = false;
            readyToPlace = false;
            currentModel = null;

            Debug.Log("Model Placed Successfully");
        }
    }
}
