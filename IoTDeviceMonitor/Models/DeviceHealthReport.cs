
namespace IoTDeviceMonitor.Models
{
    public class DeviceHealthReport
    {
        public int TotalDevices { get; }

        public int OnlineDevices { get; }

        public int OfflineDevices { get; }

        public int MaintenanceDevices { get; }

        public double OnlinePercentage =>
            CalculatePercentage(OnlineDevices);

        public double OfflinePercentage =>
            CalculatePercentage(OfflineDevices);

        public double MaintenancePercentage =>
            CalculatePercentage(MaintenanceDevices);

        public DeviceHealthReport(
            int totalDevices,
            int onlineDevices,
            int offlineDevices,
            int maintenanceDevices)
        {
            TotalDevices = totalDevices;
            OnlineDevices = onlineDevices;
            OfflineDevices = offlineDevices;
            MaintenanceDevices = maintenanceDevices;
        }

        private double CalculatePercentage(int count)
        {
            return TotalDevices == 0
                ? 0
                : (double)count / TotalDevices * 100;
        }
    }
}
