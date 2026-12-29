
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
            _filePath = filePath;
        }

        public List<Device> Load()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Device>();
            }

            string json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<List<Device>>(
                json, _options)
                ?? throw new JsonException("Invalid device data.");
        }

        public void Save(IEnumerable<Device> devices)
        {
            string json = JsonSerializer.Serialize(
                devices, _options);

            File.WriteAllText(_filePath, json);
        }
    }
}
