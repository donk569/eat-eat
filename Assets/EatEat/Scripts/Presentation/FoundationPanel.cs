using System;
using EatEat.Application.Networking;
using EatEat.Application.Scenes;
using UnityEngine;
using UnityEngine.UI;

namespace EatEat.Presentation
{
    public sealed class FoundationPanel : MonoBehaviour
    {
        [SerializeField] private InputField endpointField;
        [SerializeField] private Button hostButton;
        [SerializeField] private Button clientButton;
        [SerializeField] private Button stopButton;
        [SerializeField] private Button sceneButton;
        [SerializeField] private Text networkStatus;
        [SerializeField] private Text sceneStatus;

        private INetworkSession session;
        private ILocalScenes localScenes;
        private string diagnosticsPath;
        private Action<DirectEndpoint> saveEndpoint;
        private Action<Exception> reportError;
        private bool diagnosticsLoaded;

        public void Initialize(INetworkSession networkSession, ILocalScenes scenes, string scenePath,
            DirectEndpoint endpoint, Action<DirectEndpoint> save, Action<Exception> logError)
        {
            session = networkSession;
            localScenes = scenes;
            diagnosticsPath = scenePath;
            saveEndpoint = save;
            reportError = logError;
            endpointField.text = endpoint.ToString();

            endpointField.onEndEdit.AddListener(SaveEndpoint);
            hostButton.onClick.AddListener(Host);
            clientButton.onClick.AddListener(Connect);
            stopButton.onClick.AddListener(session.Stop);
            sceneButton.onClick.AddListener(ToggleDiagnostics);
            session.Changed += ShowNetworkStatus;
            ShowNetworkStatus(session.State, "Ready.");
            sceneStatus.text = "Diagnostics scene unloaded.";
        }

        private void Host() => StartSession(true);
        private void Connect() => StartSession(false);

        private void StartSession(bool host)
        {
            if (!DirectEndpoint.TryParse(endpointField.text, out var endpoint))
            {
                networkStatus.text = "Enter an IPv4 address and port, e.g. 127.0.0.1:7777.";
                return;
            }

            if (host)
                session.StartHost(endpoint);
            else
                session.StartClient(endpoint);
        }

        private void SaveEndpoint(string value)
        {
            if (DirectEndpoint.TryParse(value, out var endpoint))
                saveEndpoint(endpoint);
        }

        private void ShowNetworkStatus(SessionState state, string message)
        {
            var idle = state == SessionState.Idle;
            hostButton.interactable = idle;
            clientButton.interactable = idle;
            endpointField.interactable = idle;
            stopButton.interactable = !idle && state != SessionState.Stopping;
            networkStatus.text = message;
        }

        private async void ToggleDiagnostics()
        {
            sceneButton.interactable = false;
            try
            {
                var requested = !diagnosticsLoaded;
                diagnosticsLoaded = await localScenes.SetLoadedAsync(diagnosticsPath, requested);
                if (this)
                {
                    sceneStatus.text = diagnosticsLoaded
                        ? "Diagnostics scene loaded."
                        : "Diagnostics scene unloaded.";
                    if (diagnosticsLoaded != requested)
                        sceneStatus.text = "Unity did not complete the scene transition.";
                }
            }
            catch (Exception exception)
            {
                reportError(exception);
                if (this)
                    sceneStatus.text = "Scene operation failed. See the Console.";
            }
            finally
            {
                if (this)
                    sceneButton.interactable = true;
            }
        }

        private void OnDestroy()
        {
            if (session == null)
                return;

            session.Changed -= ShowNetworkStatus;
            endpointField.onEndEdit.RemoveListener(SaveEndpoint);
            hostButton.onClick.RemoveListener(Host);
            clientButton.onClick.RemoveListener(Connect);
            stopButton.onClick.RemoveListener(session.Stop);
            sceneButton.onClick.RemoveListener(ToggleDiagnostics);
        }
    }
}
