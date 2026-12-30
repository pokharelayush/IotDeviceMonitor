
using System;
using System.Collections.Generic;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

namespace IoTDeviceMonitor.UI
{
    public class ConsoleMenu
    {
        private readonly DeviceService _service;

        public ConsoleMenu(DeviceService service)
        {
            _service = service;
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

                        case "0":
                        case null:
                            return;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private void AddDevice()
        {
            Console.Write("Device ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Device name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("IP address: ");
            string ip = Console.ReadLine() ?? "";

            Device device = new Device(id, name, ip);

            _service.AddDevice(device);

            Console.WriteLine("Device added successfully.");
        }

        private void ViewDevices()
        {
            var devices = _service.GetAllDevices();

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

        private void SearchDevice()
        {
            Console.Write("Enter device ID: ");
            string id = Console.ReadLine() ?? "";

            Device? device = _service.FindDeviceById(id);

            if (device == null)
            {
                Console.WriteLine("Device not found.");
                return;
            }

            DisplayDevice(device);
        }

        private void UpdateStatus()
        {
            Console.Write("Enter device ID: ");
            string id = Console.ReadLine() ?? "";

            Console.WriteLine("0. Online");
            Console.WriteLine("1. Offline");
            Console.WriteLine("2. Maintenance");
            Console.Write("Select status: ");

            if (!int.TryParse(Console.ReadLine(), out int status)
                || !Enum.IsDefined(typeof(DeviceStatus), status))
            {
                Console.WriteLine("Invalid status.");
                return;
            }

            _service.UpdateDeviceStatus(id, (DeviceStatus)status);

            Console.WriteLine("Status updated successfully.");
        }

        private void SortDevices()
        {
            Console.WriteLine("\n===== Sort Devices =====");
            Console.WriteLine("1. Sort by ID");
            Console.WriteLine("2. Sort by name");
            Console.WriteLine("3. Sort by status");
            Console.WriteLine("0. Back");
            Console.Write("Select an option: ");

            IReadOnlyList<Device> devices;

            switch (Console.ReadLine())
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

                case "0":
                case null:
                    return;

                default:
                    Console.WriteLine("Invalid sorting option.");
                    return;
            }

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

        private void DisplayDevice(Device device)
        {
            Console.WriteLine(
                $"ID: {device.Id} | Name: {device.Name} | " +
                $"IP: {device.IpAddress} | Status: {device.Status}");
        }
    }
}
