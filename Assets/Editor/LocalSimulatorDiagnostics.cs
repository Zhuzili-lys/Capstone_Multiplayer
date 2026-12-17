using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.XR.CoreUtils;

// Local, read-only scene diagnostics. Requests and output stay in ignored Temp/Logs.
[InitializeOnLoad]
public static class LocalSimulatorDiagnostics
{
    static double next;
    static LocalSimulatorDiagnostics() { EditorApplication.update += Poll; }
    static void Poll()
    {
        if (EditorApplication.timeSinceStartup < next) return;
        next = EditorApplication.timeSinceStartup + 1;
        const string request = "Temp/local-simulator-snapshot.txt";
        if (!File.Exists(request)) return;
        var id = File.ReadAllText(request);
        if (SessionState.GetString("LocalSimulatorSnapshot", "") == id) return;
        SessionState.SetString("LocalSimulatorSnapshot", id);
        File.Delete(request);
        if (id.StartsWith("configure:")) Configure();
        if (id.StartsWith("smoke:")) LocalSimulatorSmokeChecks.Run();
        if (id.StartsWith("build:")) BuildAndroid();
        Snapshot();
    }
    [MenuItem("Tools/Capstone/Build local Android integration APK")]
    public static void BuildAndroid()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play mode first.");
        var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
        if (scenes.Length!=1 || scenes[0]!="Assets/Scenes/DroneRoom.unity") throw new InvalidOperationException("Expected only DroneRoom in the build.");
        Directory.CreateDirectory("Builds");
        string path="Builds/Capstone-integration-20261208.apk";
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes=scenes, target=BuildTarget.Android, locationPathName=path, options=BuildOptions.None });
        var s=result.summary;
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/android-integration-build-20261208.txt",$"UTC {DateTime.UtcNow:o}\nResult={s.result}\nErrors={s.totalErrors}\nWarnings={s.totalWarnings}\nBytes={s.totalSize}\nTime={s.totalTime}\nOutput={s.outputPath}\nUnity={Application.unityVersion}\n");
    }
    [MenuItem("Tools/Capstone/Configure local simulator")]
    public static void Configure()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play mode first.");
        var simulator = GameObject.Find("XR Interaction Simulator");
        if (simulator == null) throw new InvalidOperationException("Add the simulator prefab to DroneRoom first.");
        Undo.RecordObject(simulator, "Mark simulator editor-only");
        simulator.tag = "EditorOnly";
        if (simulator.GetComponent<EditorSimulatorHeight>() == null) Undo.AddComponent<EditorSimulatorHeight>(simulator);
        PrefabUtility.RecordPrefabInstancePropertyModifications(simulator);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(simulator.scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(simulator.scene);
    }
    [MenuItem("Tools/Capstone/Inspect local simulator")]
    public static void Snapshot()
    {
        var text = new System.Text.StringBuilder();
        text.AppendLine($"UTC {DateTime.UtcNow:o}; playing={EditorApplication.isPlaying}; paused={EditorApplication.isPaused}");
        foreach (var t in Resources.FindObjectsOfTypeAll<Transform>().Where(t => t.gameObject.scene.IsValid() &&
            (t.name.Contains("Camera") || t.name.Contains("Controller") || t.name.Contains("XR Origin") || t.name == "Turn" || t.name == "Jump" || t.name == "Teleportation" || t.name == "Drone")))
        {
            text.AppendLine($"{t.name}: active={t.gameObject.activeInHierarchy}, local={t.localPosition}, world={t.position}, rot={t.eulerAngles}");
            foreach(var b in t.GetComponents<Behaviour>()) text.AppendLine($"  {b.GetType().Name} enabled={b.enabled}");
        }
        foreach(var xr in UnityEngine.Object.FindObjectsByType<XROrigin>(FindObjectsSortMode.None))
            text.AppendLine($"XR origin offset={xr.CameraYOffset}, mode={xr.RequestedTrackingOriginMode}/{xr.CurrentTrackingOriginMode}");
        foreach(var d in InputSystem.devices) text.AppendLine($"Device {d.name}, layout={d.layout}, usages={string.Join(",",d.usages)}");
        foreach(var s in UnityEngine.Object.FindObjectsByType<DronePartSelector>(FindObjectsSortMode.None))
            text.AppendLine($"Selector right={s.rayOrigin}, left={s.leftRayOrigin}");
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/local-simulator-snapshot.txt", text.ToString());
    }
}
