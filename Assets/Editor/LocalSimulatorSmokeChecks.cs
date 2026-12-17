using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Opt-in integration checks through keyboard -> XRI simulator -> XR input actions.
// Run on a fresh Play session. No online session or hardware is exercised.
public static class LocalSimulatorSmokeChecks
{
    [Serializable] class Check { public string name; public bool passed; public string detail; }
    [Serializable] class Report { public string utc; public string scope; public List<Check> checks = new(); }
    static Report report;
    static readonly Queue<Action> steps = new();
    static double next;
    static DroneRotator drone;
    static Quaternion initial, positive;
    static Vector3 initialPosition;
    static ExplodedView exploded;
    static DronePartSelector selector;
    static int visibleBefore;
    static void Key(params Key[] keys) => InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(keys));
    static void CheckThat(string name, bool passed, string detail) => report.checks.Add(new Check { name=name, passed=passed, detail=detail });
    [MenuItem("Tools/Capstone/Run local simulator smoke checks")]
    public static void Run()
    {
        if (!EditorApplication.isPlaying || EditorApplication.isPaused) throw new InvalidOperationException("Run in unpaused Play mode.");
        if (steps.Count > 0) throw new InvalidOperationException("Checks already running.");
        drone = UnityEngine.Object.FindFirstObjectByType<DroneRotator>();
        exploded = drone.GetComponent<ExplodedView>();
        selector = drone.GetComponent<DronePartSelector>();
        visibleBefore = drone.GetComponentsInChildren<Renderer>().Count(r=>r.enabled);
        initial = drone.transform.rotation; initialPosition = drone.transform.position;
        report = new Report { utc=DateTime.UtcNow.ToString("o"), scope="Synthetic keyboard events through the running XRI simulator. Not physical keyboard, headset, multiplayer or user acceptance testing." };
        steps.Enqueue(() => {
            CheckThat("camera starts above floor", Camera.main.transform.position.y > 1f, Camera.main.transform.position.ToString());
            var s=drone.GetComponent<DronePartSelector>();
            CheckThat("both local controller rays resolved", s.rayOrigin != null && s.leftRayOrigin != null, $"right={s.rayOrigin}; left={s.leftRayOrigin}");
            Key(UnityEngine.InputSystem.Key.L);
        });
        steps.Enqueue(() => {
            positive=drone.transform.rotation;
            CheckThat("right stick produces positive 45 degree Y step", Quaternion.Angle(positive,Quaternion.AngleAxis(45,Vector3.up)*initial)<0.1f, positive.eulerAngles.ToString());
        });
        steps.Enqueue(() => { CheckThat("holding stick does not repeat",Quaternion.Angle(positive,drone.transform.rotation)<0.1f,drone.transform.eulerAngles.ToString()); Key(); });
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.J));
        steps.Enqueue(() => { CheckThat("recenter then reverse returns to start",Quaternion.Angle(initial,drone.transform.rotation)<0.1f,drone.transform.eulerAngles.ToString());Key(); });
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.Digit3));
        steps.Enqueue(() => Key());
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.L));
        steps.Enqueue(() => { CheckThat("stick click switches to X axis",Quaternion.Angle(drone.transform.rotation,Quaternion.AngleAxis(45,Vector3.right)*initial)<0.1f,drone.transform.eulerAngles.ToString());Key(); });
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.J));
        steps.Enqueue(() => Key());
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.Digit3));
        steps.Enqueue(() => Key());
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.L));
        steps.Enqueue(() => { CheckThat("second click switches to Z axis",Quaternion.Angle(drone.transform.rotation,Quaternion.AngleAxis(45,Vector3.forward)*initial)<0.1f,drone.transform.eulerAngles.ToString());Key(); });
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.J));
        steps.Enqueue(() => Key());
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.Digit3));
        steps.Enqueue(() => Key());
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.Digit2));
        steps.Enqueue(() => {CheckThat("secondary button explodes model", exploded.exploded,"exploded="+exploded.exploded);Key();});
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.Digit2));
        steps.Enqueue(() => {CheckThat("secondary button collapses model", !exploded.exploded,"exploded="+exploded.exploded);Key();});
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.LeftShift,UnityEngine.InputSystem.Key.T));
        steps.Enqueue(() => {
            var selected=(Transform)typeof(DronePartSelector).GetField("selected",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(selector);
            CheckThat("left trigger selects hovered part",selected!=null,selected!=null?selected.name:"no selected part");Key();
        });
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.LeftShift,UnityEngine.InputSystem.Key.Digit1));
        steps.Enqueue(() => {
            int visible=drone.GetComponentsInChildren<Renderer>().Count(r=>r.enabled);
            CheckThat("left primary hides selected part",visible==visibleBefore-1,$"before={visibleBefore}, after={visible}");Key();
        });
        steps.Enqueue(() => Key(UnityEngine.InputSystem.Key.Digit1));
        steps.Enqueue(() => {
            int visible=drone.GetComponentsInChildren<Renderer>().Count(r=>r.enabled);
            CheckThat("right primary pointing away restores all parts",visible==visibleBefore,$"before={visibleBefore}, after={visible}");Key();
        });
        next=EditorApplication.timeSinceStartup+1;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }
    static void Tick()
    {
        if (!EditorApplication.isPlaying) { Finish(); return; }
        if (EditorApplication.timeSinceStartup < next) return;
        next=EditorApplication.timeSinceStartup+0.6;
        try { if(steps.Count>0) steps.Dequeue()(); else Finish(); }
        catch(Exception e) { CheckThat("test execution",false,e.ToString());Finish(); }
    }
    static void Finish()
    {
        EditorApplication.update -= Tick;
        steps.Clear();
        if(Keyboard.current!=null) Key();
        if(drone!=null) {drone.transform.SetPositionAndRotation(initialPosition,initial);}
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/local-simulator-smoke.json",JsonUtility.ToJson(report,true));
    }
}
