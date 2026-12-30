using System;

namespace IoTDeviceMonitor.Models
{
    public class SensorDevice : Device
    {
        public string MeasurementType { get; private set; }

        public SensorDevice(
            string id,
            string name,
            string ipAddress,
            string measurementType)
            : base(id, name, ipAddress)
        {
            if (string.IsNullOrWhiteSpace(measurementType))
            {
                throw new ArgumentException(
                    "Measurement type cannot be empty.");
            }

            MeasurementType = measurementType.Trim();
        }

        public override string GetDeviceDetails()
        {
            return $"Type: Sensor | Measurement: {MeasurementType}";
        }
    }
}