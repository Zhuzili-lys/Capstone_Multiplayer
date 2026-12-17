using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// Opt-in local regression checks; does not open, save or edit the user's scene.
public static class DroneRotationChecks
{
    static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName;
    static string RequestPath => Path.Combine(ProjectRoot, "Temp/run-drone-rotation-checks.txt");
    static string ReportPath => Path.Combine(ProjectRoot, "Logs/drone-rotation-checks.json");
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    [Serializable] class Result { public string name; public bool passed; public string detail; }
    [Serializable] class Report { public string utc; public string scope; public List<Result> checks = new List<Result>(); }

    [InitializeOnLoadMethod]
    static void OnReload()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(RequestPath)) return;
            string request = File.ReadAllText(RequestPath);
            if (SessionState.GetString("DroneRotationChecks.Request", "") == request) return;
            SessionState.SetString("DroneRotationChecks.Request", request);
            Run();
        };
    }

    [MenuItem("Tools/Capstone/Run rotation checks")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Run these checks outside Play mode.");
        var report = new Report { utc = DateTime.UtcNow.ToString("o"), scope = "Editor/local behaviour only; not RPC delivery, shared-state or headset verification." };
        var root = new GameObject("Rotation check fixture") { hideFlags = HideFlags.HideAndDontSave };
        DroneRotator rot = null;
        try
        {
            rot = root.AddComponent<DroneRotator>();
            object Field(string name) => typeof(DroneRotator).GetField(name, Private).GetValue(rot);
            object Call(string name, params object[] args) => typeof(DroneRotator).GetMethod(name, Private).Invoke(rot, args);
            if (Field("stickAction") == null) Call("OnEnable");
            void Check(string name, Func<bool> predicate)
            {
                try { bool passed = predicate(); report.checks.Add(new Result { name = name, passed = passed, detail = passed ? "pass" : "unexpected outcome" }); }
                catch (Exception e) { report.checks.Add(new Result { name = name, passed = false, detail = e.ToString() }); }
            }
            int Input(float x) => (int)Call("ConsumeStick", x);
            Check("one step while held; recenter permits reverse", () =>
                Input(0.8f) == 1 && Input(1f) == 0 && Input(-1f) == 0 && Input(0f) == 0 && Input(-0.8f) == -1);
            Check("threshold boundaries and noise", () =>
                Input(0.3f) == 0 && Input(0.69f) == 0 && Input(0.7f) == 1 && Input(0.31f) == 0 && Input(0.7f) == 0 && Input(0.3f) == 0 && Input(0.7f) == 1);
            Check("no grip binding; right stick and click bindings", () =>
                ((InputAction)Field("stickAction")).bindings[0].path == "<XRController>{RightHand}/{Primary2DAxis}" &&
                ((InputAction)Field("axisClickAction")).bindings[0].path == "<XRController>{RightHand}/{Primary2DAxisClick}");
            Check("world Y step from arbitrary orientation", () =>
            {
                root.transform.rotation = Quaternion.Euler(23, 37, 11);
                Quaternion expected = Quaternion.AngleAxis(45, Vector3.up) * root.transform.rotation;
                rot.Rotate(); return Quaternion.Angle(root.transform.rotation, expected) < 0.05f;
            });
            Check("positive and negative steps cancel", () =>
            {
                Quaternion initial = root.transform.rotation; rot.Rotate(); rot.RotateReverse();
                return Quaternion.Angle(initial, root.transform.rotation) < 0.05f;
            });
            Check("axis cycle Y X Z Y", () =>
            {
                rot.CycleAxis(); bool x = (DroneRotator.Axis)Field("currentAxis") == DroneRotator.Axis.X;
                rot.CycleAxis(); bool z = (DroneRotator.Axis)Field("currentAxis") == DroneRotator.Axis.Z;
                rot.CycleAxis(); return x && z && (DroneRotator.Axis)Field("currentAxis") == DroneRotator.Axis.Y;
            });
            Check("eight steps close full turn on every axis", () =>
            {
                bool ok = true;
                for (int a = 0; a < 3; a++)
                {
                    Quaternion initial = root.transform.rotation;
                    for (int i = 0; i < 8; i++) rot.Rotate();
                    ok &= Quaternion.Angle(initial, root.transform.rotation) < 0.05f; rot.CycleAxis();
                }
                return ok;
            });
            Check("visible centre ignores hidden renderer and handles no visible parts", () =>
            {
                var visible = GameObject.CreatePrimitive(PrimitiveType.Cube); visible.hideFlags = HideFlags.HideAndDontSave;
                visible.transform.SetParent(root.transform, false); visible.transform.localPosition = new Vector3(2, 0, 0);
                var hidden = GameObject.CreatePrimitive(PrimitiveType.Cube); hidden.hideFlags = HideFlags.HideAndDontSave;
                hidden.transform.SetParent(root.transform, false); hidden.transform.localPosition = new Vector3(20, 0, 0);
                hidden.GetComponent<Renderer>().enabled = false;
                Vector3 centre = visible.GetComponent<Renderer>().bounds.center;
                bool ok = Vector3.Distance((Vector3)Call("Centre"), centre) < 0.0001f;
                rot.Rotate(); ok &= Vector3.Distance(visible.GetComponent<Renderer>().bounds.center, centre) < 0.0001f;
                visible.GetComponent<Renderer>().enabled = false;
                return ok && Vector3.Distance((Vector3)Call("Centre"), root.transform.position) < 0.0001f;
            });
            Check("input actions disposed and recreated after disable", () =>
            {
                Call("OnDisable"); bool released = Field("stickAction") == null && Field("axisClickAction") == null;
                Call("OnEnable"); return released && ((InputAction)Field("stickAction")).enabled && Input(-0.8f) == -1;
            });
            Check("invalid hysteresis configuration repaired", () =>
            {
                rot.pushThreshold = 0; rot.releaseThreshold = 1; Call("OnValidate");
                return rot.pushThreshold > 0 && rot.releaseThreshold >= 0 && rot.releaseThreshold < rot.pushThreshold;
            });
        }
        catch (Exception e) { report.checks.Add(new Result { name = "fixture setup", passed = false, detail = e.ToString() }); }
        finally
        {
            if (rot != null) typeof(DroneRotator).GetMethod("OnDisable", Private).Invoke(rot, null);
            UnityEngine.Object.DestroyImmediate(root);
            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath)); File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true));
        }
        int passedCount = report.checks.FindAll(c => c.passed).Count;
        Debug.Log($"Rotation checks: {passedCount}/{report.checks.Count} passed. {ReportPath}. No multiplayer/headset test performed.");
    }
}
