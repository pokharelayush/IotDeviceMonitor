using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Logging;
using IoTDeviceMonitor.Reporting;
using IoTDeviceMonitor.Algorithms;

namespace IoTDeviceMonitor.UI
{
    public class ConsoleMenu
    {
        private readonly DeviceService _service;
        private readonly IAuditLogger _auditLogger;
        private readonly IReportExporter _reportExporter;

        public ConsoleMenu(
            DeviceService service,
            IAuditLogger auditLogger,
            IReportExporter reportExporter)
        {
            _service = service
                ?? throw new ArgumentNullException(nameof(service));

            _auditLogger = auditLogger
                ?? throw new ArgumentNullException(nameof(auditLogger));

            _reportExporter = reportExporter
                ?? throw new ArgumentNullException(nameof(reportExporter));
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n===== IoT Device Monitor =====");
                Console.WriteLine("1. Add device");
                Console.WriteLine("2. View all devices");
                Console.WriteLine("3. Search device");
                Console.WriteLine("4. Update device status");
                Console.WriteLine("5. Sort devices");
                Console.WriteLine("6. Device health report");
                Console.WriteLine("7. Export health report to CSV");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddDevice();
                            break;

                        case "2":
                            ViewDevices();
                            break;

                        case "3":
                            SearchDevice();
                            break;

                        case "4":
                            UpdateStatus();
                            break;

                        case "5":
                            SortDevices();
                            break;

                        case "6":
                            ShowHealthReport();
                            break;

                        case "7":
                            ExportHealthReport();
                            break;

                        case "0":
                        case null:
                            WriteAudit(
                                "APPLICATION_EXIT",
                                "Application closed.");
                            return;

                        default:
                            RejectInput("Invalid menu option.");
                            break;
                    }
                }
                catch (ArgumentException ex)
                {
                    RejectInput(ex.Message);
                }
                catch (IOException ex)
                {
                    HandleOperationError("FILE_ERROR", ex);
                }
                catch (UnauthorizedAccessException ex)
                {
                    HandleOperationError("ACCESS_ERROR", ex);
                }
                catch (JsonException ex)
                {
                    HandleOperationError("JSON_ERROR", ex);
                }
            }
        }

        private void AddDevice()
        {
            Console.WriteLine("\n===== Select Device Type =====");
            Console.WriteLine("1. Router");
            Console.WriteLine("2. Camera");
            Console.WriteLine("3. Sensor");
            Console.WriteLine("4. Generic device");
            Console.WriteLine("0. Back");
            Console.Write("Select device type: ");

            string? deviceType = Console.ReadLine();

            if (deviceType == "0" || deviceType == null)
            {
                return;
            }

            if (deviceType != "1" &&
                deviceType != "2" &&
                deviceType != "3" &&
                deviceType != "4")
            {
                RejectInput("Invalid device type.");
                return;
            }

            Console.Write("Device ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Device name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("IP address: ");
            string ip = Console.ReadLine() ?? "";

            // Store derived objects through a base-class reference.
            Device device;

            switch (deviceType)
            {
                case "1":
                    Console.Write("Connected clients: ");

                    if (!int.TryParse(
                        Console.ReadLine(), out int connectedClients)
                        || connectedClients < 0)
                    {
                        RejectInput(
                            "Enter a valid non-negative client count.");
                        return;
                    }

                    device = new RouterDevice(
                        id, name, ip, connectedClients);
                    break;

                case "2":
                    Console.Write("Recording enabled (Y/N): ");

                    string recordingInput =
                        (Console.ReadLine() ?? "")
                        .Trim()
                        .ToUpperInvariant();

                    if (recordingInput != "Y" &&
                        recordingInput != "N")
                    {
                        RejectInput("Please enter Y or N.");
                        return;
                    }

                    device = new CameraDevice(
                        id, name, ip, recordingInput == "Y");
                    break;

                case "3":
                    Console.Write("Measurement type: ");

                    string measurementType =
                        Console.ReadLine() ?? "";

                    device = new SensorDevice(
                        id, name, ip, measurementType);
                    break;

                case "4":
                    Console.Write("Device description: ");

                    string description =
                        Console.ReadLine() ?? "";

                    device = new GenericDevice(
                        id, name, ip, description);
                    break;

                default:
                    return;
            }

            _service.AddDevice(device);

            Console.WriteLine("Device added successfully.");
        }

        private void ViewDevices()
        {
            DisplayDevices(_service.GetAllDevices());
        }

        private void SearchDevice()
        {
            Console.Write("Enter device ID: ");

            string id = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(id))
            {
                RejectInput("Device ID cannot be empty.");
                return;
            }

            Device? device = _service.FindDeviceById(id);

            if (device == null)
            {
                Console.WriteLine("Device not found.");

                WriteAudit(
                    "SEARCH_NOT_FOUND",
                    $"Device ID: {id}");

                return;
            }

            DisplayDevice(device);
        }

        private void UpdateStatus()
        {
            Console.Write("Enter device ID: ");

            string id = (Console.ReadLine() ?? "").Trim();

            Console.WriteLine("0. Online");
            Console.WriteLine("1. Offline");
            Console.WriteLine("2. Maintenance");
            Console.Write("Select status: ");

            if (!int.TryParse(Console.ReadLine(), out int status)
                || !Enum.IsDefined(typeof(DeviceStatus), status))
            {
                RejectInput("Invalid device status.");
                return;
            }

            _service.UpdateDeviceStatus(
                id, (DeviceStatus)status);

            Console.WriteLine("Status updated successfully.");
        }

        private void SortDevices()
        {
            if (_service.GetAllDevices().Count == 0)
            {
                Console.WriteLine("No devices available to sort.");
                return;
            }

            Console.WriteLine("\n===== Select Sorting Algorithm =====");

            Console.WriteLine(
                $"Current algorithm: {_service.CurrentSortStrategyName}");

            Console.WriteLine("1. Insertion Sort (manual)");
            Console.WriteLine("2. LINQ OrderBy (built-in)");
            Console.WriteLine("3. Keep current algorithm");
            Console.WriteLine("0. Back");
            Console.Write("Select an algorithm: ");

            IDeviceSortStrategy? selectedStrategy = null;

            switch (Console.ReadLine())
            {
                case "1":
                    selectedStrategy = new InsertionSortStrategy();
                    break;

                case "2":
                    selectedStrategy = new LinqSortStrategy();
                    break;

                case "3":
                    break;

                case "0":
                case null:
                    return;

                default:
                    RejectInput("Invalid sorting algorithm.");
                    return;
            }

            Console.WriteLine("\n===== Select Sorting Property =====");
            Console.WriteLine("1. Sort by ID");
            Console.WriteLine("2. Sort by name");
            Console.WriteLine("3. Sort by status");
            Console.WriteLine("0. Back");
            Console.Write("Select an option: ");

            string? property = Console.ReadLine();

            if (property == "0" || property == null)
            {
                return;
            }

            if (property != "1" &&
                property != "2" &&
                property != "3")
            {
                RejectInput("Invalid sorting property.");
                return;
            }

            // Change the strategy only after both selections
            // have been successfully validated.
            if (selectedStrategy != null)
            {
                _service.SetSortStrategy(selectedStrategy);
            }

            IReadOnlyList<Device> devices;

            switch (property)
            {
                case "1":
                    devices = _service.SortById();
                    break;

                case "2":
                    devices = _service.SortByName();
                    break;

                case "3":
                    devices = _service.SortByStatus();
                    break;

                default:
                    return;
            }

            Console.WriteLine("\n===== Sorted Devices =====");

            Console.WriteLine(
                $"Algorithm: {_service.CurrentSortStrategyName}");

            Console.WriteLine(
                $"Total devices: {devices.Count}");

            DisplayDevices(devices);
        }

        private void ShowHealthReport()
        {
            DeviceHealthReport report =
                _service.GenerateHealthReport();

            Console.WriteLine("\n===== Device Health Report =====");

            Console.WriteLine(
                $"Total devices: {report.TotalDevices}");

            Console.WriteLine(
                $"Online: {report.OnlineDevices} " +
                $"({report.OnlinePercentage:F2}%)");

            Console.WriteLine(
                $"Offline: {report.OfflineDevices} " +
                $"({report.OfflinePercentage:F2}%)");

            Console.WriteLine(
                $"Maintenance: {report.MaintenanceDevices} " +
                $"({report.MaintenancePercentage:F2}%)");
        }

        private void ExportHealthReport()
        {
            const string fileName = "health_report.csv";

            DeviceHealthReport report =
                _service.GenerateHealthReport();

            _reportExporter.Export(
                report,
                _service.GetAllDevices(),
                fileName);

            string fullPath = Path.GetFullPath(fileName);

            Console.WriteLine(
                "Health report exported successfully.");

            Console.WriteLine($"File location: {fullPath}");

            WriteAudit(
                "REPORT_EXPORTED",
                $"File: {fullPath}");
        }

        private void DisplayDevices(
            IReadOnlyList<Device> devices)
        {
            if (devices.Count == 0)
            {
                Console.WriteLine("No devices registered.");
                return;
            }

            foreach (Device device in devices)
            {
                DisplayDevice(device);
            }
        }

        private void DisplayDevice(Device device)
        {
            Console.WriteLine(
                $"ID: {device.Id} | Name: {device.Name} | " +
                $"IP: {device.IpAddress} | Status: {device.Status}");

            // Runtime polymorphism invokes the appropriate
            // implementation for the concrete device type.
            Console.WriteLine(device.GetDeviceDetails());

            Console.WriteLine(new string('-', 60));
        }

        private void RejectInput(string message)
        {
            Console.WriteLine($"Error: {message}");

            WriteAudit("INPUT_REJECTED", message);
        }

        private void HandleOperationError(
            string action, Exception exception)
        {
            Console.WriteLine(
                $"Operation failed: {exception.Message}");

            WriteAudit(action, exception.Message);
        }

        // An unavailable audit file should not terminate the menu.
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