using System;

namespace IoTDeviceMonitor.Models
{
    public class RouterDevice : Device
    {
        public int ConnectedClients { get; private set; }

        public RouterDevice(
            string id,
            string name,
            string ipAddress,
            int connectedClients)
            : base(id, name, ipAddress)
        {
            if (connectedClients < 0)
            {
                throw new ArgumentException(
                    "Connected clients cannot be negative.");
            }

            ConnectedClients = connectedClients;
        }

        public override string GetDeviceDetails()
        {
            return $"Type: Router | Connected clients: {ConnectedClients}";
        }
    }
}