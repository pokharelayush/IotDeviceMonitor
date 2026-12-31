using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Tests.TestDoubles;

namespace IoTDeviceMonitor.Tests.Services;

[TestClass]
public sealed class RollbackTests
{
    [TestMethod]
    public void FailedAdd_ShouldRemoveUnsavedDevice()
    {
        var logger = new FakeAuditLogger();

        var service = new DeviceService(
            new FailingDeviceRepository(),
            logger,
            new InsertionSortStrategy());

        var device = new RouterDevice(
            "D001", "Router", "192.168.1.1", 12);

        Assert.ThrowsExactly<IOException>(() =>
            service.AddDevice(device));

        Assert.AreEqual(0, service.GetAllDevices().Count);

        Assert.IsTrue(logger.Entries.Any(
            entry => entry.Action == "SAVE_FAILED"));
    }

    [TestMethod]
    public void FailedStatusUpdate_ShouldRestorePreviousStatus()
    {
        var device = new RouterDevice(
            "D001", "Router", "192.168.1.1", 12);

        device.UpdateStatus(DeviceStatus.Online);

        var logger = new FakeAuditLogger();

        var service = new DeviceService(
            new FailingDeviceRepository(
                new List<Device> { device }),
            logger,
            new InsertionSortStrategy());

        Assert.ThrowsExactly<IOException>(() =>
            service.UpdateDeviceStatus(
                "D001", DeviceStatus.Offline));

        var result = service.FindDeviceById("D001");

        Assert.IsNotNull(result);
        Assert.AreEqual(DeviceStatus.Online, result.Status);

        Assert.IsTrue(logger.Entries.Any(
            entry => entry.Action == "SAVE_FAILED"));
    }
}
