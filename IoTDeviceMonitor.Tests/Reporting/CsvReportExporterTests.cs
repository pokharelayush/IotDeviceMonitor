using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Reporting;

namespace IoTDeviceMonitor.Tests.Reporting;

[TestClass]
public sealed class CsvReportExporterTests
{
    [TestMethod]
    public void Export_ShouldCreateReportWithStatisticsAndDeviceDetails()
    {
        string directory = Path.Combine(
            Path.GetTempPath(),
            "IoTDeviceMonitorTests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(directory);

        try
        {
            string filePath = Path.Combine(
                directory, "health_report.csv");

            var router = new RouterDevice(
                "D001", "Office Router",
                "192.168.1.1", 12);

            router.UpdateStatus(DeviceStatus.Online);

            var devices = new List<Device> { router };

            var report = new DeviceHealthReport(
                1, 1, 0, 0);

            var exporter = new CsvReportExporter();

            exporter.Export(report, devices, filePath);

            Assert.IsTrue(File.Exists(filePath));

            string content = File.ReadAllText(filePath);

            Assert.IsTrue(content.Contains(
                "IoT Device Health Report"));

            Assert.IsTrue(content.Contains(
                "\"Online\",\"1\",\"100.00\""));

            Assert.IsTrue(content.Contains(
                "\"Offline\",\"0\",\"0.00\""));

            Assert.IsTrue(content.Contains("D001"));
            Assert.IsTrue(content.Contains("Office Router"));
            Assert.IsTrue(content.Contains("192.168.1.1"));
            Assert.IsTrue(content.Contains("RouterDevice"));
            Assert.IsTrue(content.Contains(
                "Connected clients: 12"));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}