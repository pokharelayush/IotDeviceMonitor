using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Persistence
{
    public class JsonDeviceRepository : IDeviceRepository
    {
        private readonly string _filePath;

        private readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true
        };

        public JsonDeviceRepository(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "Device file path cannot be empty.");
            }

            _filePath = Path.GetFullPath(filePath);
        }

        public List<Device> Load()
        {
            string json;

            try
            {
                json = File.ReadAllText(_filePath);
            }
            catch (FileNotFoundException)
            {
                // First run: no device records exist yet.
                return new List<Device>();
            }
            catch (DirectoryNotFoundException)
            {
                return new List<Device>();
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                throw new JsonException(
                    "The device data file is empty.");
            }

            List<Device> devices;

            try
            {
                devices = JsonSerializer.Deserialize<List<Device>>(
                    json, _options)
                    ?? throw new JsonException(
                        "Invalid device data.");
            }
            catch (ArgumentException ex)
            {
                throw new JsonException(
                    "Stored device data failed validation.", ex);
            }
            catch (NotSupportedException ex)
            {
                throw new JsonException(
                    "Unsupported device data format.", ex);
            }

            ValidateDevices(devices);

            return devices;
        }

        public void Save(IEnumerable<Device> devices)
        {
            ArgumentNullException.ThrowIfNull(devices);

            List<Device> deviceList =
                new List<Device>(devices);

            ValidateDevices(deviceList);

            string json = JsonSerializer.Serialize(
                deviceList, _options);

            string directory =
                Path.GetDirectoryName(_filePath)
                ?? throw new IOException(
                    "Unable to determine the data directory.");

            Directory.CreateDirectory(directory);

            // Keep the temporary file in the same directory
            // so replacement does not cross file systems.
            string temporaryPath = Path.Combine(
                directory,
                Path.GetFileName(_filePath) +
                "." + Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                using (FileStream stream = new FileStream(
                    temporaryPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    using (StreamWriter writer =
                        new StreamWriter(
                            stream,
                            new System.Text.UTF8Encoding(false),
                            1024,
                            leaveOpen: true))
                    {
                        writer.Write(json);
                        writer.Flush();
                    }

                    // Flush buffered data before replacing
                    // the existing device file.
                    stream.Flush(flushToDisk: true);
                }

                // Replace the original only after the new
                // file has been written successfully.
                File.Move(
                    temporaryPath,
                    _filePath,
                    overwrite: true);
            }
            finally
            {
                // Remove temporary files left by failed saves.
                TryDeleteTemporaryFile(temporaryPath);
            }
        }

        private static void ValidateDevices(
            IEnumerable<Device> devices)
        {
            // HashSet provides efficient duplicate detection.
            HashSet<string> deviceIds = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (Device device in devices)
            {
                if (device == null)
                {
                    throw new JsonException(
                        "Device data contains a null record.");
                }

                if (string.IsNullOrWhiteSpace(device.Id))
                {
                    throw new JsonException(
                        "Stored device ID cannot be empty.");
                }

                if (string.IsNullOrWhiteSpace(device.Name))
                {
                    throw new JsonException(
                        $"Device {device.Id} has an empty name.");
                }

                if (!System.Net.IPAddress.TryParse(
                    device.IpAddress, out _))
                {
                    throw new JsonException(
                        $"Device {device.Id} has an invalid IP address.");
                }

                if (!Enum.IsDefined(
                    typeof(DeviceStatus), device.Status))
                {
                    throw new JsonException(
                        $"Device {device.Id} has an invalid status.");
                }

                if (!deviceIds.Add(device.Id.Trim()))
                {
                    throw new JsonException(
                        $"Duplicate stored device ID: {device.Id}");
                }
            }
        }

        private static void TryDeleteTemporaryFile(
            string temporaryPath)
        {
            try
            {
                File.Delete(temporaryPath);
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine(
                    $"Temporary file cleanup warning: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine(
                    $"Temporary file cleanup warning: {ex.Message}");
            }
        }
    }
}