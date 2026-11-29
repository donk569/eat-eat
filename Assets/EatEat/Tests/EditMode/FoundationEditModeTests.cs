using System;
using System.IO;
using EatEat.Application.Networking;
using EatEat.Domain;
using EatEat.Infrastructure.Configuration;
using NUnit.Framework;
using UnityEditor;

namespace EatEat.Tests.EditMode
{
    public sealed class FoundationEditModeTests
    {
        [TestCase("127.0.0.1:7777", "127.0.0.1", 7777)]
        [TestCase(" 192.168.0.1:65535 ", "192.168.0.1", 65535)]
        public void EndpointAcceptsCanonicalIpv4AndPort(string value, string address, int port)
        {
            Assert.That(DirectEndpoint.TryParse(value, out var endpoint), Is.True);
            Assert.That(endpoint.Address, Is.EqualTo(address));
            Assert.That(endpoint.Port, Is.EqualTo(port));
        }

        [TestCase(null)]
        [TestCase("127.0.0.1:0")]
        [TestCase("127.0.0.1:65536")]
        [TestCase("localhost:7777")]
        [TestCase("127.1:7777")]
        [TestCase("[::1]:7777")]
        [TestCase("0.0.0.0:7777")]
        [TestCase("255.255.255.255:7777")]
        public void EndpointRejectsInvalidInput(string value)
        {
            Assert.That(DirectEndpoint.TryParse(value, out var endpoint), Is.False);
            Assert.That(endpoint, Is.Null);
        }

        [TestCase(-1, false)]
        [TestCase(0, true)]
        [TestCase(3, true)]
        [TestCase(4, false)]
        public void SessionCapacityIncludesTheHost(int occupiedSlots, bool accepted)
        {
            Assert.That(SessionCapacity.CanJoin(occupiedSlots), Is.EqualTo(accepted));
        }

        [Test]
        public void PreferencesRoundTripAndReplaceExistingValues()
        {
            var directory = Path.Combine(Path.GetTempPath(), "EatEatTests", Guid.NewGuid().ToString("N"));
            var path = Path.Combine(directory, "preferences.json");
            try
            {
                var store = new LocalPreferencesStore(path);
                DirectEndpoint.TryParse("127.0.0.1:7777", out var fallback);
                DirectEndpoint.TryParse("127.0.0.1:8888", out var updated);
                Assert.That(store.Load(fallback), Is.SameAs(fallback));
                store.Save(fallback);
                store.Save(updated);
                Assert.That(store.Load(fallback).ToString(), Is.EqualTo(updated.ToString()));
                Assert.That(Directory.GetFiles(directory), Has.Length.EqualTo(1));

                File.WriteAllText(path, "{\"version\":99,\"endpoint\":\"127.0.0.1:9999\"}");
                Assert.That(store.Load(fallback), Is.SameAs(fallback));
                File.WriteAllText(path, "{malformed");
                Assert.That(store.Load(fallback), Is.SameAs(fallback));
            }
            finally
            {
                if (Directory.Exists(directory))
                {
                    File.Delete(path);
                    Directory.Delete(directory);
                }
            }
        }

        [Test]
        public void BuildStartsWithBootstrapAndIncludesItsConfiguredDiagnosticsScene()
        {
            var config = AssetDatabase.LoadAssetAtPath<StartupConfig>(
                "Assets/EatEat/Config/StartupConfig.asset");
            Assert.That(config, Is.Not.Null);
            var enabledScenes = Array.FindAll(EditorBuildSettings.scenes, scene => scene.enabled);
            Assert.That(enabledScenes[0].path, Is.EqualTo("Assets/EatEat/Scenes/Bootstrap.unity"));
            Assert.That(Array.Exists(enabledScenes, scene => scene.path == config.DiagnosticsScenePath), Is.True);
            Assert.That(config.GetDefaultEndpoint().ToString(), Is.EqualTo("127.0.0.1:7777"));
        }
    }
}
