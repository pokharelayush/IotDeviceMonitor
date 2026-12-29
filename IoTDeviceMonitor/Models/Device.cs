
using System;
using System.Net;
using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.Models
{
    public enum DeviceStatus
    {
        Online,
        Offline,
        Maintenance
    }

    public class Device
    {
        public string Id { get; private set; }

        public string Name { get; private set; }

        public string IpAddress { get; private set; }

        [JsonInclude]
        public DeviceStatus Status { get; private set; }
            = DeviceStatus.Offline;

        public Device(string id, string name, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Device ID cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Device name cannot be empty.");
            }

            if (!IPAddress.TryParse(ipAddress, out _))
            {
                throw new ArgumentException("Invalid IP address.");
            }

            Id = id;
            Name = name;
            IpAddress = ipAddress;
        }

        public void UpdateStatus(DeviceStatus status)
        {
            if (!Enum.IsDefined(typeof(DeviceStatus), status))
            {
                throw new ArgumentException("Invalid device status.");
            }

            Status = status;
        }
    }
}
