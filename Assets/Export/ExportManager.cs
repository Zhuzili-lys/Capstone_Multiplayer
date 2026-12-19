using System;
using System.IO;
using System.Threading.Tasks;
using GLTFast.Export;
using SimpleFileBrowser;
using UnityEngine;
using UnityEngine.Events;

namespace MRUAV.Exporting
{
    [DisallowMultipleComponent]
    [AddComponentMenu("MR UAV/Export Manager")]
    public sealed class ExportManager : MonoBehaviour
    {
        [Serializable] public sealed class StatusEvent : UnityEvent<string> { }

        [Tooltip("The model, or the object under which the importer creates its meshes.")]
        [SerializeField] GameObject modelRoot;
        [Tooltip("Optional panel to hide while choosing a file. Keep this component outside it.")]
        [SerializeField] GameObject mainMenu;
        [SerializeField] UnityEvent onDialogOpened = new UnityEvent();
        [SerializeField] StatusEvent onStatus = new StatusEvent();

        public string CurrentPath { get; private set; }
        public bool IsBusy { get; private set; }

        MeshFilter savedMesh;
        bool waitingForDialog, restoreMenu;
        int revision;

        public void SetModelRoot(GameObject root)
        {
            modelRoot = root;
            ResetSaveTarget();
        }

        public void ResetSaveTarget()
        {
            revision++;
            CurrentPath = null;
            savedMesh = null;
        }

        [ContextMenu("Save (Play Mode)")]
        public void Save() => Begin(false);

        [ContextMenu("Save As (Play Mode)")]
        public void SaveAs() => Begin(true);

        void Begin(bool saveAs)
        {
            if (!Application.isPlaying || !isActiveAndEnabled || IsBusy || FileBrowser.IsOpen) return;
            var root = modelRoot;
            var mesh = FindVisibleMesh(root);
            if (!mesh)
            {
                Report("Import a model with a visible mesh before saving.", true);
                return;
            }

            if (savedMesh != mesh) ResetSaveTarget();
            IsBusy = true;
            int request = revision;
            if (!saveAs && !string.IsNullOrEmpty(CurrentPath))
            {
                _ = WriteAsync(root, mesh, request, CurrentPath);
                return;
            }

            try
            {
                FileBrowser.SetFilters(false, ".glb");
                FileBrowser.SetDefaultFilter(".glb");
                FileBrowser.ShowFileOverwriteDialog = true;
                string folder = null;
#if UNITY_ANDROID && !UNITY_EDITOR
                folder = Application.persistentDataPath;
#endif
                if (!string.IsNullOrEmpty(CurrentPath) && !IsContentUri(CurrentPath))
                {
                    var previous = Path.GetDirectoryName(CurrentPath);
                    if (Directory.Exists(previous)) folder = previous;
                }

                waitingForDialog = true;
                bool opened = FileBrowser.ShowSaveDialog(
                    paths =>
                    {
                        if (!this || !waitingForDialog) return;
                        ClosePanel();
                        if (paths == null || paths.Length != 1 || string.IsNullOrWhiteSpace(paths[0]))
                        {
                            IsBusy = false;
                            Report("No destination selected.");
                            return;
                        }
                        _ = WriteAsync(root, mesh, request, paths[0]);
                    },
                    Cancel, FileBrowser.PickMode.Files, initialPath: folder,
                    initialFilename: $"Drone_{DateTime.Now:yyyyMMdd_HHmmss}.glb",
                    title: "Save model as GLB", saveButtonText: "Save");
                if (!opened)
                {
                    Cancel();
                    Report("Could not open the save dialog.", true);
                    return;
                }
                restoreMenu = mainMenu && mainMenu.activeSelf && !transform.IsChildOf(mainMenu.transform);
                if (restoreMenu) mainMenu.SetActive(false);
                onDialogOpened?.Invoke();
            }
            catch (Exception ex)
            {
                Cancel();
                Debug.LogException(ex, this);
            }
        }

        static MeshFilter FindVisibleMesh(GameObject root)
        {
            if (!root || !root.activeInHierarchy) return null;
            foreach (var mesh in root.GetComponentsInChildren<MeshFilter>())
                if (mesh.sharedMesh && mesh.sharedMesh.vertexCount > 0 &&
                    mesh.TryGetComponent<MeshRenderer>(out var renderer) && renderer.enabled)
                    return mesh;
            return null;
        }

        bool StillCurrent(GameObject root, MeshFilter mesh, int request) =>
            this && isActiveAndEnabled && Application.isPlaying && request == revision &&
            root && root == modelRoot && mesh && mesh == FindVisibleMesh(root);

        static bool IsContentUri(string path) =>
            path.StartsWith("content://", StringComparison.OrdinalIgnoreCase);

        async Task WriteAsync(GameObject root, MeshFilter mesh, int request, string path)
        {
            string staging = null;
            try
            {
                if (!StillCurrent(root, mesh, request)) return;
                bool contentUri = IsContentUri(path);
                if (!contentUri && !path.EndsWith(".glb", StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Choose a file with the .glb extension.");

                // Finish the entire binary before touching an existing model.
                string folder = contentUri ? Application.temporaryCachePath : Path.GetDirectoryName(path);
                staging = Path.Combine(folder, $".{Guid.NewGuid():N}.tmp");
                var exporter = new GameObjectExport(new ExportSettings { Format = GltfFormat.Binary });
                if (!exporter.AddScene(new[] { root }, root.name))
                    throw new InvalidOperationException("glTFast could not collect the model.");
                using (var stream = new FileStream(staging, FileMode.CreateNew, FileAccess.ReadWrite))
                {
                    if (!await exporter.SaveToStreamAndDispose(stream) || stream.Length < 20)
                        throw new IOException("glTFast did not produce a complete GLB.");
                }
                if (!StillCurrent(root, mesh, request)) return;

                if (contentUri)
                {
                    FileBrowserHelpers.CopyFile(staging, path);
                    if (FileBrowserHelpers.GetFilesize(path) != new FileInfo(staging).Length)
                        throw new IOException("The selected provider could not confirm the file size.");
                }
                else if (File.Exists(path))
                    File.Replace(staging, path, null);
                else
                    File.Move(staging, path);

                savedMesh = mesh;
                CurrentPath = path;
                Report("Saved model to " + path);
            }
            catch (Exception ex)
            {
                if (this) Report("Save failed. " + ex.Message, true);
            }
            finally
            {
                IsBusy = false;
                if (staging != null && File.Exists(staging))
                {
                    try { File.Delete(staging); }
                    catch (Exception ex) { Debug.LogWarning(ex.Message); }
                }
            }
        }

        void ClosePanel()
        {
            waitingForDialog = false;
            if (restoreMenu && mainMenu) mainMenu.SetActive(true);
            restoreMenu = false;
        }

        void Cancel()
        {
            if (!waitingForDialog) return;
            if (FileBrowser.IsOpen) FileBrowser.HideDialog();
            ClosePanel();
            IsBusy = false;
        }

        void OnDisable()
        {
            revision++;
            Cancel();
        }

        void Report(string message, bool warning = false)
        {
            if (warning) Debug.LogWarning(message, this);
            else Debug.Log(message, this);
            onStatus?.Invoke(message);
        }
    }
}
