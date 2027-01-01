using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Algorithms;

namespace IoTDeviceMonitor.Tests.Algorithms;

[TestClass]
public sealed class SortingStrategyTests
{
    private static List<Device> CreateDevices()
    {
        return new List<Device>
        {
            new RouterDevice(
                "D003", "Alpha", "192.168.1.3", 5),

            new RouterDevice(
                "D001", "Charlie", "192.168.1.1", 10),

            new RouterDevice(
                "D002", "Bravo", "192.168.1.2", 15)
        };
    }

    private static int CompareId(Device first, Device second)
    {
        return StringComparer.OrdinalIgnoreCase.Compare(
            first.Id, second.Id);
    }

    private static int CompareName(Device first, Device second)
    {
        return StringComparer.OrdinalIgnoreCase.Compare(
            first.Name, second.Name);
    }

    private static int CompareStatus(Device first, Device second)
    {
        int result = first.Status.CompareTo(second.Status);

        return result != 0
            ? result
            : CompareId(first, second);
    }

    [TestMethod]
    public void InsertionSort_ShouldSortById()
    {
        var strategy = new InsertionSortStrategy();

        var result = strategy.Sort(CreateDevices(), CompareId);

        CollectionAssert.AreEqual(
            new[] { "D001", "D002", "D003" },
            result.Select(device => device.Id).ToArray());
    }

    [TestMethod]
    public void InsertionSort_ShouldSortByName()
    {
        var strategy = new InsertionSortStrategy();

        var result = strategy.Sort(CreateDevices(), CompareName);

        CollectionAssert.AreEqual(
            new[] { "Alpha", "Bravo", "Charlie" },
            result.Select(device => device.Name).ToArray());
    }

    [TestMethod]
    public void InsertionSort_ShouldSortByStatus()
    {
        var devices = CreateDevices();

        devices[0].UpdateStatus(DeviceStatus.Maintenance);
        devices[1].UpdateStatus(DeviceStatus.Online);
        devices[2].UpdateStatus(DeviceStatus.Offline);

        var strategy = new InsertionSortStrategy();

        var result = strategy.Sort(devices, CompareStatus);

        CollectionAssert.AreEqual(
            new[] { "D001", "D002", "D003" },
            result.Select(device => device.Id).ToArray());
    }

    [TestMethod]
    public void LinqSort_ShouldSortById()
    {
        var strategy = new LinqSortStrategy();

        var result = strategy.Sort(CreateDevices(), CompareId);

        CollectionAssert.AreEqual(
            new[] { "D001", "D002", "D003" },
            result.Select(device => device.Id).ToArray());
    }

    [TestMethod]
    public void LinqSort_ShouldSortByName()
    {
        var strategy = new LinqSortStrategy();

        var result = strategy.Sort(CreateDevices(), CompareName);

        CollectionAssert.AreEqual(
            new[] { "Alpha", "Bravo", "Charlie" },
            result.Select(device => device.Name).ToArray());
    }

    [TestMethod]
    public void LinqSort_ShouldSortByStatusWithoutChangingOriginal()
    {
        var devices = CreateDevices();

        devices[0].UpdateStatus(DeviceStatus.Maintenance);
        devices[1].UpdateStatus(DeviceStatus.Online);
        devices[2].UpdateStatus(DeviceStatus.Offline);

        var strategy = new LinqSortStrategy();

        var result = strategy.Sort(devices, CompareStatus);

        CollectionAssert.AreEqual(
            new[] { "D001", "D002", "D003" },
            result.Select(device => device.Id).ToArray());

        CollectionAssert.AreEqual(
            new[] { "D003", "D001", "D002" },
            devices.Select(device => device.Id).ToArray());
    }
}