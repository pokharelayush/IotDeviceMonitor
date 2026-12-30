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

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "DeviceType")]
    [JsonDerivedType(typeof(RouterDevice), "Router")]
    [JsonDerivedType(typeof(CameraDevice), "Camera")]
    [JsonDerivedType(typeof(SensorDevice), "Sensor")]
    [JsonDerivedType(typeof(GenericDevice), "Generic")]
    public abstract class Device
    {
        public string Id { get; private set; }

        public string Name { get; private set; }

        public string IpAddress { get; private set; }

        [JsonInclude]
        public DeviceStatus Status { get; private set; }
            = DeviceStatus.Offline;

        protected Device(string id, string name, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException(
                    "Device ID cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Device name cannot be empty.");
            }

            if (!IPAddress.TryParse(ipAddress, out _))
            {
                throw new ArgumentException(
                    "Invalid IP address.");
            }

            Id = id.Trim();
            Name = name.Trim();
            IpAddress = ipAddress;
        }

        public void UpdateStatus(DeviceStatus status)
        {
            if (!Enum.IsDefined(typeof(DeviceStatus), status))
            {
                throw new ArgumentException(
                    "Invalid device status.");
            }

            Status = status;
        }

        // Each derived device provides its own details.
        public abstract string GetDeviceDetails();
    }
}