using System;

namespace EatEat.Application.Networking
{
    public enum SessionState { Idle, StartingHost, Hosting, Connecting, Connected, Stopping }

    public interface INetworkSession
    {
        SessionState State { get; }
        event Action<SessionState, string> Changed;

        bool StartHost(DirectEndpoint endpoint);
        bool StartClient(DirectEndpoint endpoint);
        void Stop();
    }
}
