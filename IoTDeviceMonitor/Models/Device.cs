using System;
using System.Net;
using System.Net.Sockets;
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

            if (!IsValidIpAddress(ipAddress))
            {
                throw new ArgumentException(
                    "Invalid IP address.");
            }

            Id = id.Trim();
            Name = name.Trim();
            IpAddress = ipAddress;
        }

        public static bool IsValidIpAddress(string? ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                return false;
            }

            // Reject whitespace, URI brackets and scope identifiers.
            if (ipAddress != ipAddress.Trim() ||
                ipAddress.Contains('[') ||
                ipAddress.Contains(']') ||
                ipAddress.Contains('%'))
            {
                return false;
            }

            if (!IPAddress.TryParse(
                ipAddress, out IPAddress? parsedAddress))
            {
                return false;
            }

            if (parsedAddress.AddressFamily ==
                AddressFamily.InterNetwork)
            {
                return IsStrictIPv4(ipAddress);
            }

            if (parsedAddress.AddressFamily ==
                AddressFamily.InterNetworkV6)
            {
                // IPv6 addresses containing an embedded IPv4
                // address must also use strict IPv4 notation.
                if (ipAddress.Contains('.'))
                {
                    int separator =
                        ipAddress.LastIndexOf(':');

                    if (separator < 0)
                    {
                        return false;
                    }

                    string embeddedIPv4 =
                        ipAddress.Substring(separator + 1);

                    return IsStrictIPv4(embeddedIPv4);
                }

                return true;
            }

            return false;
        }

        private static bool IsStrictIPv4(string ipAddress)
        {
            string[] octets = ipAddress.Split('.');

            // IPv4 requires exactly four decimal octets.
            if (octets.Length != 4)
            {
                return false;
            }

            foreach (string octet in octets)
            {
                if (octet.Length == 0 || octet.Length > 3)
                {
                    return false;
                }

                // Reject ambiguous leading-zero notation.
                if (octet.Length > 1 && octet[0] == '0')
                {
                    return false;
                }

                foreach (char character in octet)
                {
                    if (character < '0' || character > '9')
                    {
                        return false;
                    }
                }

                if (!byte.TryParse(octet, out _))
                {
                    return false;
                }
            }

            return true;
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