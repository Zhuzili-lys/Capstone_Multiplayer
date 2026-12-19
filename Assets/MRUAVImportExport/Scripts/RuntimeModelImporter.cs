using System;
using System.IO;
using GLTFast;
using SimpleFileBrowser;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace MRUAV.Importing
{
    [RequireComponent(typeof(GltfAsset))]
    public class RuntimeModelImporter : MonoBehaviour
    {
        [Header("Model Placement")]
        public ModelPlacement modelPlacement;

        private bool isLoading;
        private bool isLoaded;
        private GameObject menuHiddenForPicker;

        public void ImportModel()
        {
            if (isLoading || isLoaded || FileBrowser.IsOpen)
                return;

            if (modelPlacement == null || modelPlacement.playerCamera == null)
            {
                Debug.LogError("Assign Model Placement and its Player Camera before importing.", this);
                return;
            }

            try
            {
                FileBrowser.SetFilters(false, new FileBrowser.Filter("GLB Models", ".glb"));
                FileBrowser.SetDefaultFilter(".glb");

    #if UNITY_ANDROID
                // Preview the Quest layout in Play Mode when Android is the build target.
                ConfigureHeadsetPicker();
    #else
                if (UnityEngine.XR.XRSettings.isDeviceActive)
                    ConfigureHeadsetPicker();
    #endif

    #if UNITY_ANDROID && !UNITY_EDITOR
                // App files remain accessible even if the system folder picker is unavailable.
                FileBrowser.AddQuickLink("App files", Application.persistentDataPath);
                bool previousAskPermissions = FileBrowser.AskPermissions;
                try
                {
                    if (FileBrowserHelpers.ShouldUseSAF)
                        FileBrowser.AskPermissions = false;
                    ShowPicker();
                }
                finally
                {
                    FileBrowser.AskPermissions = previousAskPermissions;
                }
    #else
                ShowPicker();
    #endif
            }
            catch (Exception exception)
            {
                if (FileBrowser.IsOpen)
                    FileBrowser.HideDialog();
                RestorePickerMenu();
                Debug.LogException(exception, this);
            }
        }

        private void ShowPicker()
        {
            bool opened = FileBrowser.ShowLoadDialog(
                OnFileSelected, RestorePickerMenu, FileBrowser.PickMode.Files,
                allowMultiSelection: false, title: "Import 3D Model", loadButtonText: "Import");
            if (!opened)
                RestorePickerMenu();
        }

        // Called by ExportManager's persistent On Dialog Opened event.
        public void AlignSaveDialog()
        {
    #if UNITY_ANDROID
            ConfigureHeadsetPicker();
    #else
            if (UnityEngine.XR.XRSettings.isDeviceActive)
                ConfigureHeadsetPicker();
    #endif
        }

        private void ConfigureHeadsetPicker()
        {
            var picker = FileBrowser.Instance;
            var canvas = picker.GetComponent<Canvas>();
            var rect = picker.GetComponent<RectTransform>();
            var view = modelPlacement.playerCamera;
            var eventCamera = view.GetComponent<Camera>();

            if (canvas == null || rect == null || eventCamera == null)
                throw new InvalidOperationException("The XR file picker needs a Canvas and the XR Camera.");

            // Position the dialog at opening time without parenting it to the headset.
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = eventCamera;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(900f, 650f);
            rect.localScale = Vector3.one * 0.0013f;
            rect.SetPositionAndRotation(view.position + view.forward * 1.1f, view.rotation);

            var trackedRaycaster = picker.GetComponent<TrackedDeviceGraphicRaycaster>();
            if (trackedRaycaster == null)
                trackedRaycaster = picker.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();
            trackedRaycaster.enabled = true;

            // Keep mouse input available for the Editor preview.
            var mouseRaycaster = picker.GetComponent<GraphicRaycaster>();
            if (mouseRaycaster != null)
                mouseRaycaster.enabled = Application.isEditor || !UnityEngine.XR.XRSettings.isDeviceActive;

            var menu = modelPlacement.mainMenu;
            if (menu != null && menu.activeSelf)
            {
                menuHiddenForPicker = menu;
                menu.SetActive(false);
            }
        }

        private void OnFileSelected(string[] paths)
        {
            if (paths == null || paths.Length == 0 || string.IsNullOrEmpty(paths[0]))
            {
                RestorePickerMenu();
                return;
            }

            LoadSelectedModel(paths[0]);
        }

        private void RestorePickerMenu()
        {
            if (menuHiddenForPicker != null)
                menuHiddenForPicker.SetActive(true);
            menuHiddenForPicker = null;
        }

        private async void LoadSelectedModel(string filePath)
        {
            if (isLoading || isLoaded)
                return;

            isLoading = true;
            string localPath = null;

            try
            {
                localPath = Path.Combine(Application.temporaryCachePath, Guid.NewGuid() + ".glb");
                FileBrowserHelpers.CopyFile(filePath, localPath);
                if (!File.Exists(localPath) || new FileInfo(localPath).Length == 0)
                    throw new IOException("The selected GLB could not be copied to the app cache.");

                isLoaded = await GetComponent<GltfAsset>().Load(new Uri(localPath).AbsoluteUri);
                if (!isLoaded)
                {
                    Debug.LogError("glTFast could not load the selected GLB.", this);
                    return;
                }

                Debug.Log("Successfully Imported", this);
                modelPlacement.BeginPlacement(transform);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
            finally
            {
                isLoading = false;
                if (!isLoaded)
                    RestorePickerMenu();
                else
                    menuHiddenForPicker = null;

                if (localPath != null)
                {
                    try { File.Delete(localPath); }
                    catch (IOException exception) { Debug.LogWarning(exception.Message, this); }
                    catch (UnauthorizedAccessException exception) { Debug.LogWarning(exception.Message, this); }
                }
            }
        }
    }
}
