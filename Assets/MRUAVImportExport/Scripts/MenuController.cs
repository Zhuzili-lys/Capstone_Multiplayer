using UnityEngine;
using UnityEngine.XR;
using UnityEngine.InputSystem;

namespace MRUAV.Importing
{
    public class MenuController : MonoBehaviour
    {
        [Header("Menu Settings")]
        public GameObject mainMenu;

        [Header("VR Settings")]
        public float holdDuration = 3f;
        public float triggerThreshold = 0.8f;

        [Header("PC Settings")]
        public bool enableKeyboard = true;
        public Key menuKey = Key.U;

        private float holdTimer = 0f;
        private bool hasTriggered = false;

        void Start()
        {
            if (mainMenu == null)
            {
                Debug.LogError("Main Menu is not assigned!");
                enabled = false;
                return;
            }

            mainMenu.SetActive(false);
#if UNITY_EDITOR
            Debug.Log($"[ImportExport] Menu key = {menuKey}, enabled = {enableKeyboard}, keyboard detected = {Keyboard.current != null}", this);
#endif
        }

        void Update()
        {
            bool pickerOpen = SimpleFileBrowser.FileBrowser.IsOpen;
            CheckKeyboardInput(pickerOpen);

            // Let the file picker own trigger clicks while it is visible.
            if (pickerOpen)
            {
                holdTimer = 0f;
                hasTriggered = false;
                return;
            }

            CheckVRInput();
        }

        // PC keyboard input
        void CheckKeyboardInput(bool pickerOpen)
        {
            var keyboard = Keyboard.current;
            if (!enableKeyboard || keyboard == null || menuKey == Key.None ||
                !keyboard[menuKey].wasPressedThisFrame)
                return;

            HandleMenuKey(pickerOpen);
        }

#if UNITY_EDITOR
        // Game view may deliver a key event without a corresponding device update.
        // Keep this fallback local to Play Mode and ignore OS key repeat.
        bool editorKeyHeld;
        int lastPressFrame = -2;

        void OnGUI()
        {
            if (!enableKeyboard || menuKey != Key.U || !mainMenu)
                return;

            var e = Event.current;
            if (e.keyCode != KeyCode.U) return;
            if (e.type == EventType.KeyUp)
                editorKeyHeld = false;
            else if (e.type == EventType.KeyDown && !editorKeyHeld)
            {
                editorKeyHeld = true;
                HandleMenuKey(SimpleFileBrowser.FileBrowser.IsOpen);
            }
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused) editorKeyHeld = false;
        }
#endif

        void HandleMenuKey(bool pickerOpen)
        {
#if UNITY_EDITOR
            // A single press may reach both Input System and the Game view.
            if (Time.frameCount - lastPressFrame <= 1) return;
            lastPressFrame = Time.frameCount;
#endif
            var events = UnityEngine.EventSystems.EventSystem.current;
            var selected = events ? events.currentSelectedGameObject : null;
            bool typing = selected &&
                ((selected.TryGetComponent<TMPro.TMP_InputField>(out var tmp) && tmp.isFocused) ||
                 (selected.TryGetComponent<UnityEngine.UI.InputField>(out var field) && field.isFocused));
#if UNITY_EDITOR
            string action = pickerOpen ? "ignored (file picker)" : typing ? "ignored (text input)" : "toggle menu";
            Debug.Log($"[ImportExport] {menuKey} pressed - {action}", this);
#endif
            if (!pickerOpen && !typing)
                ToggleMenu();
        }

        // VR controller input
        void CheckVRInput()
        {
            var leftHand =
                InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);

            var rightHand =
                InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

            leftHand.TryGetFeatureValue(
                UnityEngine.XR.CommonUsages.trigger,
                out float leftTrigger);

            rightHand.TryGetFeatureValue(
                UnityEngine.XR.CommonUsages.trigger,
                out float rightTrigger);

            if (leftTrigger > triggerThreshold &&
                rightTrigger > triggerThreshold)
            {
                holdTimer += Time.unscaledDeltaTime;

                if (holdTimer >= holdDuration && !hasTriggered)
                {
                    ToggleMenu();
                    hasTriggered = true;
                }
            }
            else
            {
                holdTimer = 0f;
                hasTriggered = false;
            }
        }

        // Toggle menu
        public void ToggleMenu()
        {
            if (mainMenu.activeSelf)
                CloseMenu();
            else
                OpenMenu();
        }

        // Open menu
        public void OpenMenu()
        {
            mainMenu.SetActive(true);

            if (enableKeyboard && Keyboard.current != null)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            Debug.Log("Main Menu Opened");
        }

        // Close menu
        public void CloseMenu()
        {
            mainMenu.SetActive(false);

            Debug.Log("Main Menu Closed");
        }
    }
}
