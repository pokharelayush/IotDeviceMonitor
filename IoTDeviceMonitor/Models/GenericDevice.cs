using System;

namespace IoTDeviceMonitor.Models
{
    public class GenericDevice : Device
    {
        public string Description { get; private set; }

        public GenericDevice(
            string id,
            string name,
            string ipAddress,
            string description)
            : base(id, name, ipAddress)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException(
                    "Device description cannot be empty.");
            }

            Description = description.Trim();
        }

        public override string GetDeviceDetails()
        {
            return $"Type: Generic | Description: {Description}";
        }
    }
}