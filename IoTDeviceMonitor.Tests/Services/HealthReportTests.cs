using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Tests.TestDoubles;

namespace IoTDeviceMonitor.Tests.Services;

[TestClass]
public sealed class HealthReportTests
{
    private static DeviceService CreateService()
    {
        return new DeviceService(
            new InMemoryDeviceRepository(),
            new FakeAuditLogger(),
            new InsertionSortStrategy());
    }

    private static Device CreateDevice(
        string id, DeviceStatus status)
    {
        var device = new RouterDevice(
            id, "Router", "192.168.1.1", 5);

        device.UpdateStatus(status);

        return device;
    }

    [TestMethod]
    public void EmptyCollection_ShouldReturnZeroStatistics()
    {
        var service = CreateService();

        var report = service.GenerateHealthReport();

        Assert.AreEqual(0, report.TotalDevices);
        Assert.AreEqual(0, report.OnlineDevices);
        Assert.AreEqual(0, report.OfflineDevices);
        Assert.AreEqual(0, report.MaintenanceDevices);

        Assert.AreEqual(0.0, report.OnlinePercentage);
        Assert.AreEqual(0.0, report.OfflinePercentage);
        Assert.AreEqual(0.0, report.MaintenancePercentage);
    }

    [TestMethod]
    public void MixedStatuses_ShouldCalculateCorrectStatistics()
    {
        var service = CreateService();

        service.AddDevice(
            CreateDevice("D001", DeviceStatus.Online));

        service.AddDevice(
            CreateDevice("D002", DeviceStatus.Online));

        service.AddDevice(
            CreateDevice("D003", DeviceStatus.Offline));

        service.AddDevice(
            CreateDevice("D004", DeviceStatus.Maintenance));

        var report = service.GenerateHealthReport();

        Assert.AreEqual(4, report.TotalDevices);
        Assert.AreEqual(2, report.OnlineDevices);
        Assert.AreEqual(1, report.OfflineDevices);
        Assert.AreEqual(1, report.MaintenanceDevices);

        Assert.AreEqual(50.0, report.OnlinePercentage);
        Assert.AreEqual(25.0, report.OfflinePercentage);
        Assert.AreEqual(25.0, report.MaintenancePercentage);
    }

    [TestMethod]
    public void AllOnlineDevices_ShouldReturnOneHundredPercent()
    {
        var service = CreateService();

        service.AddDevice(
            CreateDevice("D001", DeviceStatus.Online));

        service.AddDevice(
            CreateDevice("D002", DeviceStatus.Online));

        var report = service.GenerateHealthReport();

        Assert.AreEqual(2, report.TotalDevices);
        Assert.AreEqual(2, report.OnlineDevices);
        Assert.AreEqual(100.0, report.OnlinePercentage);
        Assert.AreEqual(0.0, report.OfflinePercentage);
        Assert.AreEqual(0.0, report.MaintenancePercentage);
    }
}
