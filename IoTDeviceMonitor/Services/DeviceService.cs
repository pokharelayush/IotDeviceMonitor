
using System;
using System.Collections.Generic;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services
{
    public class DeviceService
    {
        private readonly List<Device> _devices = new List<Device>();

        public void AddDevice(Device device)
        {
            if (device == null)
            {
                throw new ArgumentNullException(nameof(device));
            }

            if (FindDeviceById(device.Id) != null)
            {
                throw new ArgumentException("Device ID already exists.");
            }

            _devices.Add(device);
        }

        public Device? FindDeviceById(string id)
        {
            foreach (Device device in _devices)
            {
                if (string.Equals(device.Id, id,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return device;
                }
            }

            return null;
        }

        public IReadOnlyList<Device> GetAllDevices()
        {
            return _devices.AsReadOnly();
        }

        public void UpdateDeviceStatus(string id, DeviceStatus status)
        {
            Device? device = FindDeviceById(id);

            if (device == null)
            {
                throw new ArgumentException("Device not found.");
            }

            device.UpdateStatus(status);
        }
    }
}
