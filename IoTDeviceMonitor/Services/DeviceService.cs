
using System;
using System.Collections.Generic;
using System.Linq;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Persistence;

namespace IoTDeviceMonitor.Services
{
    public class DeviceService
    {
        private readonly List<Device> _devices;
        private readonly IDeviceRepository _repository;

        public DeviceService(IDeviceRepository repository)
        {
            _repository = repository
                ?? throw new ArgumentNullException(nameof(repository));

            _devices = _repository.Load();
        }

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

            try
            {
                _repository.Save(_devices);
            }
            catch
            {
                _devices.Remove(device);
                throw;
            }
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

            DeviceStatus previousStatus = device.Status;

            device.UpdateStatus(status);

            try
            {
                _repository.Save(_devices);
            }
            catch
            {
                device.UpdateStatus(previousStatus);
                throw;
            }
        }

        public IReadOnlyList<Device> SortById()
        {
            return _devices
                .OrderBy(device => device.Id,
                    StringComparer.OrdinalIgnoreCase)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<Device> SortByName()
        {
            return _devices
                .OrderBy(device => device.Name,
                    StringComparer.OrdinalIgnoreCase)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<Device> SortByStatus()
        {
            return _devices
                .OrderBy(device => device.Status)
                .ThenBy(device => device.Id,
                    StringComparer.OrdinalIgnoreCase)
                .ToList()
                .AsReadOnly();
        }

        public DeviceHealthReport GenerateHealthReport()
        {
            int total = _devices.Count;

            int online = _devices.Count(
                device => device.Status == DeviceStatus.Online);

            int offline = _devices.Count(
                device => device.Status == DeviceStatus.Offline);

            int maintenance = _devices.Count(
                device => device.Status == DeviceStatus.Maintenance);

            return new DeviceHealthReport(
                total, online, offline, maintenance);
        }
    }
}
