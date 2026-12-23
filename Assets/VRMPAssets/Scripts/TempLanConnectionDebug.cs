using System;
using System.Net;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.InputSystem;

namespace XRMultiplayer
{
    /// <summary>
    /// LocalOnly demo connection shortcuts.
    /// Press H to host the local room or J to join using the -ip command-line argument.
    /// 调用的就是 Lobby UI 上 Host Local Room / Join Local Room 按钮同名的两个方法。
    /// </summary>
    public class TempLanConnectionDebug : MonoBehaviour
    {
        static TempLanConnectionDebug s_Instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if (s_Instance != null)
                return;

            var go = new GameObject("~Temp LAN Connection Debug");
            DontDestroyOnLoad(go);
            s_Instance = go.AddComponent<TempLanConnectionDebug>();
            Debug.Log("[TempLAN] Ready. Press H = Host Local Room, J = Join Local Room.");
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || XRINetworkGameManager.Instance == null)
                return;

            // 已经在联机中就不再响应，避免重复 StartHost/StartClient 报错。
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
                return;

            if (keyboard.hKey.wasPressedThisFrame)
                Debug.Log($"[TempLAN] HostLocalConnection -> {XRINetworkGameManager.Instance.HostLocalConnection()}");

            if (keyboard.jKey.wasPressedThisFrame)
                JoinLocalConnection();
        }

        void JoinLocalConnection()
        {
            if (NetworkManager.Singleton == null)
            {
                Debug.LogError("[TempLAN] NetworkManager is not available yet.");
                return;
            }

            var transport = NetworkManager.Singleton.NetworkConfig.NetworkTransport as UnityTransport;
            if (transport == null)
            {
                Debug.LogError("[TempLAN] UnityTransport is not configured; check that Session Type is LocalOnly.");
                return;
            }

            if (TryGetArgument("-ip", out string hostAddress))
            {
                if (!IPAddress.TryParse(hostAddress, out IPAddress parsedAddress) ||
                    parsedAddress.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    Debug.LogError($"[TempLAN] Invalid IPv4 address for -ip: {hostAddress}");
                    return;
                }

                var connectionData = transport.ConnectionData;
                transport.SetConnectionData(
                    true,
                    hostAddress,
                    connectionData.Port,
                    connectionData.ServerListenAddress);
            }
            else
            {
                Debug.Log("[TempLAN] No -ip argument supplied; using the default address (127.0.0.1).");
            }

            Debug.Log($"[TempLAN] JoinLocalConnection -> {XRINetworkGameManager.Instance.JoinLocalConnection()}");
        }

        static bool TryGetArgument(string name, out string value)
        {
            string[] args = Environment.GetCommandLineArgs();
            string prefix = name + "=";

            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    value = args[i + 1];
                    return true;
                }

                if (args[i].StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    value = args[i].Substring(prefix.Length);
                    return true;
                }
            }

            value = null;
            return false;
        }
    }
}
