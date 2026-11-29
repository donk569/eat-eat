using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace EatEat.Application.Networking
{
    public sealed class DirectEndpoint
    {
        private DirectEndpoint(string address, ushort port)
        {
            Address = address;
            Port = port;
        }

        public string Address { get; }
        public ushort Port { get; }

        public static bool TryParse(string value, out DirectEndpoint endpoint)
        {
            endpoint = null;
            if (string.IsNullOrWhiteSpace(value) || value.Length > 32)
                return false;

            var parts = value.Trim().Split(':');
            if (parts.Length != 2 ||
                !IPAddress.TryParse(parts[0], out var address) ||
                address.AddressFamily != AddressFamily.InterNetwork ||
                parts[0] != address.ToString() ||
                address.Equals(IPAddress.Any) || address.Equals(IPAddress.Broadcast) ||
                !ushort.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var port) ||
                port == 0)
                return false;

            endpoint = new DirectEndpoint(address.ToString(), port);
            return true;
        }

        public override string ToString() => Address + ":" + Port.ToString(CultureInfo.InvariantCulture);
    }
}
