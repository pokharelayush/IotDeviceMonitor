using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Algorithms;
using IoTDeviceMonitor.Tests.TestDoubles;

namespace IoTDeviceMonitor.Tests.Services;

[TestClass]
public sealed class DeviceServiceSortingTests
{
    private static DeviceService CreateService(bool useLinq)
    {
        IDeviceSortStrategy strategy = useLinq
            ? new LinqSortStrategy()
            : new InsertionSortStrategy();

        var service = new DeviceService(
            new InMemoryDeviceRepository(),
            new FakeAuditLogger(),
            strategy);

        service.AddDevice(new RouterDevice(
            "D004", "Alpha", "192.168.1.4", 5));

        service.AddDevice(new RouterDevice(
            "D002", "Delta", "192.168.1.2", 10));

        service.AddDevice(new RouterDevice(
            "D003", "Bravo", "192.168.1.3", 15));

        service.AddDevice(new RouterDevice(
            "D001", "Charlie", "192.168.1.1", 20));

        service.UpdateDeviceStatus(
            "D004", DeviceStatus.Online);

        service.UpdateDeviceStatus(
            "D002", DeviceStatus.Maintenance);

        service.UpdateDeviceStatus(
            "D003", DeviceStatus.Online);

        return service;
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void SortById_ShouldReturnCorrectOrder(bool useLinq)
    {
        var service = CreateService(useLinq);

        var result = service.SortById();

        CollectionAssert.AreEqual(
            new[] { "D001", "D002", "D003", "D004" },
            result.Select(device => device.Id).ToArray());
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void SortByName_ShouldReturnCorrectOrder(bool useLinq)
    {
        var service = CreateService(useLinq);

        var result = service.SortByName();

        CollectionAssert.AreEqual(
            new[] { "D004", "D003", "D001", "D002" },
            result.Select(device => device.Id).ToArray());
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void SortByStatus_ShouldUseIdAsTieBreaker(bool useLinq)
    {
        var service = CreateService(useLinq);

        var result = service.SortByStatus();

        CollectionAssert.AreEqual(
            new[] { "D003", "D004", "D001", "D002" },
            result.Select(device => device.Id).ToArray());

        CollectionAssert.AreEqual(
            new[]
            {
                DeviceStatus.Online,
                DeviceStatus.Online,
                DeviceStatus.Offline,
                DeviceStatus.Maintenance
            },
            result.Select(device => device.Status).ToArray());
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Sorting_ShouldPreserveRegistrationOrder(bool useLinq)
    {
        var service = CreateService(useLinq);

        service.SortById();
        service.SortByName();
        service.SortByStatus();

        CollectionAssert.AreEqual(
            new[] { "D004", "D002", "D003", "D001" },
            service.GetAllDevices()
                .Select(device => device.Id).ToArray());
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void EmptyCollection_ShouldSortSuccessfully(bool useLinq)
    {
        IDeviceSortStrategy strategy = useLinq
            ? new LinqSortStrategy()
            : new InsertionSortStrategy();

        var service = new DeviceService(
            new InMemoryDeviceRepository(),
            new FakeAuditLogger(),
            strategy);

        Assert.AreEqual(0, service.SortById().Count);
        Assert.AreEqual(0, service.SortByName().Count);
        Assert.AreEqual(0, service.SortByStatus().Count);
    }

    [TestMethod]
    public void ChangingStrategy_ShouldPreserveSortingResults()
    {
        var service = CreateService(false);

        Assert.AreEqual(
            "Insertion Sort", service.CurrentSortStrategyName);

        var originalResult = service.SortByStatus()
            .Select(device => device.Id).ToArray();

        service.SetSortStrategy(new LinqSortStrategy());

        Assert.AreEqual(
            "LINQ OrderBy", service.CurrentSortStrategyName);

        var newResult = service.SortByStatus()
            .Select(device => device.Id).ToArray();

        CollectionAssert.AreEqual(originalResult, newResult);
    }
}
