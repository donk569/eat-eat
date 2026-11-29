using System;
using System.Collections.Generic;
using EatEat.Application.Networking;
using EatEat.Domain;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

namespace EatEat.Infrastructure.Networking
{
    public sealed class NgoNetworkSession : INetworkSession, IDisposable
    {
        private const string SessionFull = "Session full.";
        private readonly NetworkManager manager;
        private readonly UnityTransport transport;
        private readonly string hostListenAddress;
        private readonly HashSet<ulong> reservedClientIds = new HashSet<ulong>();
        private string stopMessage;
        private bool disposed;

        public NgoNetworkSession(NetworkManager manager, UnityTransport transport, string hostListenAddress)
        {
            this.manager = manager ? manager : throw new ArgumentNullException(nameof(manager));
            this.transport = transport ? transport : throw new ArgumentNullException(nameof(transport));
            this.hostListenAddress = hostListenAddress;

            manager.NetworkConfig.NetworkTransport = transport;
            manager.NetworkConfig.ConnectionApproval = true;
            manager.ConnectionApprovalCallback = ApproveConnection;
            manager.OnConnectionEvent += OnConnectionChanged;
            manager.OnClientStopped += OnClientStopped;
            manager.OnTransportFailure += OnTransportFailure;
        }

        public SessionState State { get; private set; }
        public event Action<SessionState, string> Changed;

        public bool StartHost(DirectEndpoint endpoint) => Start(endpoint, true);
        public bool StartClient(DirectEndpoint endpoint) => Start(endpoint, false);

        private bool Start(DirectEndpoint endpoint, bool host)
        {
            if (endpoint == null)
                throw new ArgumentNullException(nameof(endpoint));

            if (disposed || State != SessionState.Idle || manager.IsListening || manager.ShutdownInProgress)
                return false;

            stopMessage = null;
            reservedClientIds.Clear();
            Report(host ? SessionState.StartingHost : SessionState.Connecting,
                host ? "Starting host." : "Connecting to host.");

            try
            {
                transport.SetConnectionData(endpoint.Address, endpoint.Port, host ? hostListenAddress : null);
                if (host ? manager.StartHost() : manager.StartClient())
                {
                    if (host && State == SessionState.StartingHost)
                        Report(SessionState.Hosting, "Host listening.");

                    return true;
                }
            }
            catch (Exception exception)
            {
                GameLog.Error("Network", exception);
                if (manager.IsListening || manager.ShutdownInProgress)
                {
                    BeginStop("Network start failed.");
                    return false;
                }
            }

            Report(SessionState.Idle, "Network start failed.");
            return false;
        }

        private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request,
            NetworkManager.ConnectionApprovalResponse response)
        {
            var clientId = request.ClientNetworkId;
            // NGO applies approval responses after invoking the callbacks. Reserve each accepted seat immediately.
            reservedClientIds.RemoveWhere(id => !manager.PendingClients.ContainsKey(id));
            var accepted = clientId == NetworkManager.ServerClientId || reservedClientIds.Contains(clientId) ||
                           SessionCapacity.CanJoin(manager.ConnectedClientsIds.Count + reservedClientIds.Count);
            if (accepted && clientId != NetworkManager.ServerClientId)
                reservedClientIds.Add(clientId);

            response.Approved = accepted;
            response.CreatePlayerObject = accepted && manager.NetworkConfig.PlayerPrefab != null;
            if (!accepted)
                response.Reason = SessionFull;
        }

        public void Stop()
        {
            if (disposed || State == SessionState.Idle || State == SessionState.Stopping)
                return;

            BeginStop("Session stopped.");
        }

        private void BeginStop(string message)
        {
            stopMessage = message;
            Report(SessionState.Stopping, "Stopping session.");
            if (!manager.ShutdownInProgress)
                manager.Shutdown();
        }

        private void OnConnectionChanged(NetworkManager _, ConnectionEventData change)
        {
            if (change.EventType == ConnectionEvent.ClientDisconnected)
            {
                OnClientDisconnected(change.ClientId);
                return;
            }

            if (change.EventType != ConnectionEvent.ClientConnected)
                return;

            var clientId = change.ClientId;
            reservedClientIds.Remove(clientId);
            if (!manager.IsServer && clientId == manager.LocalClientId)
                Report(SessionState.Connected, "Client connected.");
            else if (manager.IsServer && clientId != NetworkManager.ServerClientId)
                Report(State, $"Peer connected. Players: {manager.ConnectedClientsIds.Count}.");
        }

        private void OnClientDisconnected(ulong clientId)
        {
            reservedClientIds.Remove(clientId);
            if (State == SessionState.Stopping)
                return;

            if (manager.IsServer)
            {
                if (clientId != NetworkManager.ServerClientId)
                    Report(State, "Peer disconnected.");

                return;
            }

            BeginStop(manager.DisconnectReason == SessionFull ? SessionFull : "Disconnected from host.");
        }

        private void OnTransportFailure()
        {
            if (State != SessionState.Idle && State != SessionState.Stopping)
            {
                stopMessage = "Network transport failed.";
                Report(SessionState.Stopping, "Stopping session.");
            }
        }

        private void OnClientStopped(bool wasHost)
        {
            reservedClientIds.Clear();
            Report(SessionState.Idle, stopMessage ?? "Session stopped.");
            stopMessage = null;
        }

        private void Report(SessionState state, string message)
        {
            State = state;
            GameLog.Info("Network", $"{state} | {message}");
            Changed?.Invoke(state, message);
        }

        public void Dispose()
        {
            if (disposed)
                return;

            disposed = true;
            if (!manager)
                return;

            manager.ConnectionApprovalCallback = null;
            manager.OnConnectionEvent -= OnConnectionChanged;
            manager.OnClientStopped -= OnClientStopped;
            manager.OnTransportFailure -= OnTransportFailure;

            if (manager.IsListening && !manager.ShutdownInProgress)
                manager.Shutdown();
        }
    }
}
