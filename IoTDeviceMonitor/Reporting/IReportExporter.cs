using System.Collections.Generic;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Reporting
{
    public interface IReportExporter
    {
        void Export(
            DeviceHealthReport report,
            IEnumerable<Device> devices,
            string filePath);
    }
}