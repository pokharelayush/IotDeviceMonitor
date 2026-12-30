using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Persistence;
using IoTDeviceMonitor.Logging;
using IoTDeviceMonitor.Algorithms;

namespace IoTDeviceMonitor.Services
{
    public class DeviceService
    {
        private readonly List<Device> _devices;
        private readonly IDeviceRepository _repository;
        private readonly IAuditLogger _auditLogger;

        private IDeviceSortStrategy _sortStrategy;

        public DeviceService(
            IDeviceRepository repository,
            IAuditLogger auditLogger,
            IDeviceSortStrategy sortStrategy)
        {
            _repository = repository
                ?? throw new ArgumentNullException(nameof(repository));

            _auditLogger = auditLogger
                ?? throw new ArgumentNullException(nameof(auditLogger));

            _sortStrategy = sortStrategy
                ?? throw new ArgumentNullException(nameof(sortStrategy));

            _devices = _repository.Load();

            WriteAudit(
                "DATA_LOADED",
                $"Loaded {_devices.Count} device(s).");
        }

        public void AddDevice(Device device)
        {
            if (device == null)
            {
                WriteAudit(
                    "VALIDATION_FAILED",
                    "Attempted to add a null device.");

                throw new ArgumentNullException(nameof(device));
            }

            if (FindDeviceById(device.Id) != null)
            {
                WriteAudit(
                    "DUPLICATE_REJECTED",
                    $"Device ID: {device.Id}");

                throw new ArgumentException(
                    "Device ID already exists.");
            }

            _devices.Add(device);

            try
            {
                _repository.Save(_devices);
            }
            catch (Exception ex)
            {
                // Restore the previous in-memory state.
                _devices.Remove(device);

                WriteAudit(
                    "SAVE_FAILED",
                    $"Device ID: {device.Id}. Error: {ex.Message}");

                throw;
            }

            WriteAudit(
                "DEVICE_ADDED",
                $"ID: {device.Id} | Name: {device.Name} | " +
                $"IP: {device.IpAddress}");
        }

        // Linear search: O(n) worst-case time complexity.
        public Device? FindDeviceById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            string normalizedId = id.Trim();

            foreach (Device device in _devices)
            {
                if (string.Equals(
                    device.Id,
                    normalizedId,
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

        public void UpdateDeviceStatus(
            string id,
            DeviceStatus status)
        {
            Device? device = FindDeviceById(id);

            if (device == null)
            {
                WriteAudit(
                    "STATUS_UPDATE_REJECTED",
                    $"Device not found: {id}");

                throw new ArgumentException(
                    "Device not found.");
            }

            if (!Enum.IsDefined(typeof(DeviceStatus), status))
            {
                WriteAudit(
                    "VALIDATION_FAILED",
                    $"Invalid status for device: {id}");

                throw new ArgumentException(
                    "Invalid device status.");
            }

            DeviceStatus previousStatus = device.Status;

            device.UpdateStatus(status);

            try
            {
                _repository.Save(_devices);
            }
            catch (Exception ex)
            {
                // Roll back the status if persistence fails.
                device.UpdateStatus(previousStatus);

                WriteAudit(
                    "SAVE_FAILED",
                    $"Device ID: {id}. Error: {ex.Message}");

                throw;
            }

            WriteAudit(
                "STATUS_UPDATED",
                $"ID: {device.Id} | " +
                $"{previousStatus} to {status}");
        }

        // Exposes the currently selected algorithm.
        public string CurrentSortStrategyName
        {
            get
            {
                return _sortStrategy.Name;
            }
        }

        // Strategy pattern: change the sorting implementation
        // without changing the device management logic.
        public void SetSortStrategy(
            IDeviceSortStrategy sortStrategy)
        {
            ArgumentNullException.ThrowIfNull(sortStrategy);

            string previousStrategy = _sortStrategy.Name;

            _sortStrategy = sortStrategy;

            WriteAudit(
                "SORT_STRATEGY_CHANGED",
                $"{previousStrategy} to {_sortStrategy.Name}");
        }

        public IReadOnlyList<Device> SortById()
        {
            return SortDevices(
                "ID",
                (first, second) =>
                    StringComparer.OrdinalIgnoreCase.Compare(
                        first.Id,
                        second.Id));
        }

        public IReadOnlyList<Device> SortByName()
        {
            return SortDevices(
                "Name",
                (first, second) =>
                    StringComparer.OrdinalIgnoreCase.Compare(
                        first.Name,
                        second.Name));
        }

        public IReadOnlyList<Device> SortByStatus()
        {
            return SortDevices(
                "Status",
                (first, second) =>
                {
                    int statusComparison =
                        first.Status.CompareTo(second.Status);

                    if (statusComparison != 0)
                    {
                        return statusComparison;
                    }

                    // Use ID as a secondary comparison when
                    // two devices have the same status.
                    return StringComparer.OrdinalIgnoreCase.Compare(
                        first.Id,
                        second.Id);
                });
        }

        // Both sorting algorithms use the same comparison
        // delegates, avoiding duplicated comparison logic.
        private IReadOnlyList<Device> SortDevices(
            string property,
            Comparison<Device> comparison)
        {
            IReadOnlyList<Device> sortedDevices =
                _sortStrategy.Sort(
                    _devices.AsReadOnly(),
                    comparison);

            WriteAudit(
                "DEVICES_SORTED",
                $"Property: {property} | " +
                $"Algorithm: {_sortStrategy.Name} | " +
                $"Devices: {sortedDevices.Count}");

            return sortedDevices;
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

            DeviceHealthReport report = new DeviceHealthReport(
                total, online, offline, maintenance);

            WriteAudit(
                "REPORT_GENERATED",
                $"Total: {total} | Online: {online} | " +
                $"Offline: {offline} | Maintenance: {maintenance}");

            return report;
        }

        // Logging failures must not reverse a successful data save.
        private void WriteAudit(string action, string message)
        {
            try
            {
                _auditLogger.Log(action, message);
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine(
                    $"Audit log warning: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine(
                    $"Audit log access warning: {ex.Message}");
            }
        }
    }
}