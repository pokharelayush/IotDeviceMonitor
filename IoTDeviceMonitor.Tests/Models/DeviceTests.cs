using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Tests.Models;

[TestClass]
public sealed class DeviceTests
{
    [TestMethod]
    public void ValidRouter_ShouldInitializeCorrectly()
    {
        var device = new RouterDevice(
            "D001", "Office Router", "192.168.1.1", 12);

        Assert.AreEqual("D001", device.Id);
        Assert.AreEqual("Office Router", device.Name);
        Assert.AreEqual("192.168.1.1", device.IpAddress);
        Assert.AreEqual(DeviceStatus.Offline, device.Status);
        Assert.AreEqual(12, device.ConnectedClients);
    }

    [TestMethod]
    public void EmptyId_ShouldThrowException()
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            new RouterDevice(
                "", "Office Router", "192.168.1.1", 12));
    }

    [TestMethod]
    public void EmptyName_ShouldThrowException()
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            new RouterDevice(
                "D001", "", "192.168.1.1", 12));
    }

    [TestMethod]
    public void InvalidIp_ShouldThrowException()
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            new RouterDevice(
                "D001", "Office Router", "999.999.999.999", 12));
    }

    [TestMethod]
    public void InvalidStatus_ShouldThrowException()
    {
        var device = new RouterDevice(
            "D001", "Office Router", "192.168.1.1", 12);

        Assert.ThrowsExactly<ArgumentException>(() =>
            device.UpdateStatus((DeviceStatus)99));

        Assert.AreEqual(DeviceStatus.Offline, device.Status);
    }
}