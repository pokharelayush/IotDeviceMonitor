using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Tests.TestDoubles;

namespace IoTDeviceMonitor.Tests.Services;

[TestClass]
public sealed class DeviceServiceTests
{
    private static DeviceService CreateService()
    {
        return new DeviceService(
            new InMemoryDeviceRepository(),
            new FakeAuditLogger(),
            new InsertionSortStrategy());
    }

    private static Device CreateDevice(string id)
    {
        return new RouterDevice(
            id, "Office Router", "192.168.1.1", 12);
    }

    [TestMethod]
    public void AddDevice_ShouldStoreAndSaveDevice()
    {
        var repository = new InMemoryDeviceRepository();

        var service = new DeviceService(
            repository,
            new FakeAuditLogger(),
            new InsertionSortStrategy());

        service.AddDevice(CreateDevice("D001"));

        Assert.AreEqual(1, service.GetAllDevices().Count);
        Assert.AreEqual(1, repository.SaveCount);
        Assert.AreEqual("D001", repository.Load()[0].Id);
    }

    [TestMethod]
    public void DuplicateId_ShouldBeRejected()
    {
        var service = CreateService();

        service.AddDevice(CreateDevice("D001"));

        Assert.ThrowsExactly<ArgumentException>(() =>
            service.AddDevice(CreateDevice("d001")));

        Assert.AreEqual(1, service.GetAllDevices().Count);
    }

    [TestMethod]
    public void Search_ShouldFindDeviceIgnoringCase()
    {
        var service = CreateService();

        service.AddDevice(CreateDevice("D001"));

        var result = service.FindDeviceById("d001");

        Assert.IsNotNull(result);
        Assert.AreEqual("D001", result.Id);
    }

    [TestMethod]
    public void SearchUnknownId_ShouldReturnNull()
    {
        var service = CreateService();

        service.AddDevice(CreateDevice("D001"));

        Assert.IsNull(service.FindDeviceById("D999"));
    }

    [TestMethod]
    public void UpdateStatus_ShouldUpdateAndSaveDevice()
    {
        var repository = new InMemoryDeviceRepository();

        var service = new DeviceService(
            repository,
            new FakeAuditLogger(),
            new InsertionSortStrategy());

        service.AddDevice(CreateDevice("D001"));

        service.UpdateDeviceStatus(
            "D001", DeviceStatus.Online);

        var result = service.FindDeviceById("D001");

        Assert.IsNotNull(result);
        Assert.AreEqual(DeviceStatus.Online, result.Status);
        Assert.AreEqual(2, repository.SaveCount);
    }
}
