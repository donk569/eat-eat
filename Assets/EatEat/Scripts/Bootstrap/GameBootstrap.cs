using System;
using System.IO;
using EatEat.Application.Networking;
using EatEat.Infrastructure;
using EatEat.Infrastructure.Configuration;
using EatEat.Infrastructure.Networking;
using EatEat.Infrastructure.Scenes;
using EatEat.Presentation;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace EatEat.Bootstrap
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(NetworkManager), typeof(UnityTransport))]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private StartupConfig config;
        [SerializeField] private FoundationPanel panel;
        private NgoNetworkSession networkSession;

        private void Awake()
        {
            var manager = GetComponent<NetworkManager>();
            if (NetworkManager.Singleton && NetworkManager.Singleton != manager)
            {
                Destroy(gameObject);
                return;
            }

            try
            {
                if (!config || !panel)
                    throw new InvalidOperationException("Bootstrap requires StartupConfig and FoundationPanel.");

                var defaultEndpoint = config.GetDefaultEndpoint();
                if (!DirectEndpoint.TryParse(config.HostListenAddress + ":1", out _))
                    throw new InvalidOperationException("StartupConfig requires a specific IPv4 listen address.");

                var preferences = new LocalPreferencesStore(Path.Combine(
                    UnityEngine.Application.persistentDataPath, "eat-eat-preferences.json"));
                var transport = GetComponent<UnityTransport>();
                networkSession = new NgoNetworkSession(manager, transport, config.HostListenAddress);
                panel.Initialize(networkSession, new LocalSceneLoader(), config.DiagnosticsScenePath,
                    preferences.Load(defaultEndpoint), preferences.Save, exception => GameLog.Error("Scenes", exception));

                GameLog.Info("Bootstrap", "Ready.");
            }
            catch (Exception exception)
            {
                networkSession?.Dispose();
                networkSession = null;
                GameLog.Error("Bootstrap", exception);
                enabled = false;
            }
        }

        private void Start()
        {
            if (networkSession == null || !Debug.isDebugBuild)
                return;

            var args = Environment.GetCommandLineArgs();
            for (var index = 1; index < args.Length; index++)
            {
                if (args[index] != "-eat-host" && args[index] != "-eat-client")
                    continue;

                if (index + 1 == args.Length || !DirectEndpoint.TryParse(args[index + 1], out var endpoint))
                {
                    GameLog.Warn("Bootstrap", "Expected an IPv4:port after the network smoke test option.");
                    return;
                }

                if (args[index] == "-eat-host")
                    networkSession.StartHost(endpoint);
                else
                    networkSession.StartClient(endpoint);

                return;
            }
        }

        private void OnDestroy() => networkSession?.Dispose();
    }
}
