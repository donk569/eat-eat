using EatEat.Application.Networking;
using UnityEngine;

namespace EatEat.Infrastructure.Configuration
{
    [CreateAssetMenu(menuName = "EatEat/Startup Configuration")]
    public sealed class StartupConfig : ScriptableObject
    {
        [SerializeField] private string defaultEndpoint = "127.0.0.1:7777";
        [SerializeField] private string hostListenAddress = "127.0.0.1";
        [SerializeField] private string diagnosticsScenePath =
            "Assets/EatEat/Scenes/Diagnostics.unity";

        public string HostListenAddress => hostListenAddress;
        public string DiagnosticsScenePath => diagnosticsScenePath;

        public DirectEndpoint GetDefaultEndpoint()
        {
            if (!DirectEndpoint.TryParse(defaultEndpoint, out var endpoint))
                throw new System.InvalidOperationException("Invalid default endpoint in StartupConfig.");

            return endpoint;
        }
    }
}
