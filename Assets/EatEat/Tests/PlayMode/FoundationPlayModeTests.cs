using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using EatEat.Infrastructure.Scenes;
using NUnit.Framework;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace EatEat.Tests.PlayMode
{
    public sealed class FoundationPlayModeTests
    {
        private const string BootstrapPath = "Assets/EatEat/Scenes/Bootstrap.unity";
        private const string DiagnosticsPath = "Assets/EatEat/Scenes/Diagnostics.unity";

        [UnityTearDown]
        public IEnumerator DestroyPersistentBootstrap()
        {
            var manager = NetworkManager.Singleton;
            if (!manager)
                yield break;

            if (manager.IsListening)
            {
                manager.Shutdown();
                yield return WaitUntil(() => !manager.IsListening);
            }

            UnityEngine.Object.Destroy(manager.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator BootstrapPanelLoadsAndUnloadsDiagnostics()
        {
            yield return SceneManager.LoadSceneAsync(BootstrapPath, LoadSceneMode.Single);
            Assert.That(UnityEngine.Object.FindObjectOfType<InputSystemUIInputModule>(), Is.Not.Null);
            var button = Find<Button>("ToggleDiagnostics");
            var status = Find<Text>("SceneStatus");

            button.onClick.Invoke();
            yield return WaitUntil(() => button.interactable);
            Assert.That(SceneManager.GetSceneByPath(DiagnosticsPath).isLoaded, Is.True);
            Assert.That(status.text, Is.EqualTo("Diagnostics scene loaded."));

            button.onClick.Invoke();
            yield return WaitUntil(() => button.interactable);
            Assert.That(SceneManager.GetSceneByPath(DiagnosticsPath).isLoaded, Is.False);
            Assert.That(status.text, Is.EqualTo("Diagnostics scene unloaded."));
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(BootstrapPath));
        }

        [UnityTest]
        public IEnumerator LocalSceneLoaderRejectsInvalidPathsAndConcurrentTransitions()
        {
            yield return SceneManager.LoadSceneAsync(BootstrapPath, LoadSceneMode.Single);
            var loader = new LocalSceneLoader();
            var invalid = loader.SetLoadedAsync("missing.unity", true);
            Assert.That(invalid.Exception?.GetBaseException(), Is.TypeOf<ArgumentException>());

            var load = loader.SetLoadedAsync(DiagnosticsPath, true);
            var concurrent = loader.SetLoadedAsync(DiagnosticsPath, false);
            Assert.That(concurrent.Exception?.GetBaseException(), Is.TypeOf<InvalidOperationException>());
            yield return WaitUntil(() => load.IsCompleted);
            Assert.That(load.Result, Is.True);

            var unload = loader.SetLoadedAsync(DiagnosticsPath, false);
            yield return WaitUntil(() => unload.IsCompleted);
            Assert.That(unload.Result, Is.False);
        }

        [UnityTest]
        public IEnumerator BootstrapPanelStartsAndStopsHostAndRejectsInvalidEndpoint()
        {
            yield return SceneManager.LoadSceneAsync(BootstrapPath, LoadSceneMode.Single);
            var endpoint = Find<InputField>("Endpoint");
            var status = Find<Text>("NetworkStatus");
            var host = Find<Button>("Host");
            var stop = Find<Button>("Stop");
            var manager = UnityEngine.Object.FindObjectOfType<NetworkManager>();

            endpoint.text = "invalid";
            host.onClick.Invoke();
            Assert.That(status.text, Does.Contain("IPv4"));
            Assert.That(manager.IsListening, Is.False);

            using (var socket = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)))
                endpoint.text = socket.Client.LocalEndPoint.ToString();

            for (var attempt = 0; attempt < 2; attempt++)
            {
                host.onClick.Invoke();
                yield return WaitUntil(() => manager.IsListening);
                Assert.That(manager.IsHost, Is.True);
                Assert.That(status.text, Is.EqualTo("Host listening."));
                Assert.That(host.interactable, Is.False);

                stop.onClick.Invoke();
                yield return WaitUntil(() => !manager.IsListening && host.interactable);
                Assert.That(status.text, Is.EqualTo("Session stopped."));
            }
        }

        private static T Find<T>(string objectName) where T : Component
        {
            var target = GameObject.Find(objectName);
            Assert.That(target, Is.Not.Null, $"Missing object {objectName}.");
            return target.GetComponent<T>();
        }

        private static IEnumerator WaitUntil(Func<bool> condition)
        {
            var deadline = Time.realtimeSinceStartup + 10f;
            while (!condition() && Time.realtimeSinceStartup < deadline)
                yield return null;

            Assert.That(condition(), Is.True, "Timed out during bootstrap verification.");
        }
    }
}
