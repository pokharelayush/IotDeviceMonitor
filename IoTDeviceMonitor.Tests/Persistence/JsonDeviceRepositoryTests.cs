using System.Text.Json;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Persistence;

namespace IoTDeviceMonitor.Tests.Persistence;

[TestClass]
public sealed class JsonDeviceRepositoryTests
{
    private string _directory = null!;
    private string _filePath = null!;

    [TestInitialize]
    public void Initialize()
    {
        _directory = Path.Combine(
            Path.GetTempPath(),
            "IoTDeviceMonitorTests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_directory);

        _filePath = Path.Combine(
            _directory, "devices.json");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [TestMethod]
    public void MissingFile_ShouldReturnEmptyCollection()
    {
        var repository = new JsonDeviceRepository(_filePath);

        var devices = repository.Load();

        Assert.AreEqual(0, devices.Count);
    }

    [TestMethod]
    public void SaveAndLoad_ShouldPreserveDeviceTypesAndProperties()
    {
        var repository = new JsonDeviceRepository(_filePath);

        var router = new RouterDevice(
            "D001", "Router", "192.168.1.1", 12);

        router.UpdateStatus(DeviceStatus.Online);

        var devices = new List<Device>
        {
            router,

            new CameraDevice(
                "D002", "Camera", "192.168.1.2", true),

            new SensorDevice(
                "D003", "Sensor", "192.168.1.3",
                "Temperature"),

            new GenericDevice(
                "D004", "Light", "192.168.1.4",
                "Office Lighting")
        };

        repository.Save(devices);

        var loaded = repository.Load();

        Assert.AreEqual(4, loaded.Count);

        Assert.IsInstanceOfType<RouterDevice>(loaded[0]);
        Assert.IsInstanceOfType<CameraDevice>(loaded[1]);
        Assert.IsInstanceOfType<SensorDevice>(loaded[2]);
        Assert.IsInstanceOfType<GenericDevice>(loaded[3]);

        Assert.AreEqual(
            DeviceStatus.Online, loaded[0].Status);

        Assert.AreEqual(
            12, ((RouterDevice)loaded[0]).ConnectedClients);

        Assert.IsTrue(
            ((CameraDevice)loaded[1]).RecordingEnabled);

        Assert.AreEqual(
            "Temperature",
            ((SensorDevice)loaded[2]).MeasurementType);

        Assert.AreEqual(
            "Office Lighting",
            ((GenericDevice)loaded[3]).Description);
    }

    [TestMethod]
    public void MalformedJson_ShouldThrowAndPreserveFile()
    {
        const string invalidJson = "{ invalid JSON test";

        File.WriteAllText(_filePath, invalidJson);

        var repository = new JsonDeviceRepository(_filePath);

        Assert.ThrowsExactly<JsonException>(() =>
            repository.Load());

        Assert.AreEqual(
            invalidJson, File.ReadAllText(_filePath));
    }

    [TestMethod]
    public void DuplicateIds_ShouldBeRejectedWithoutOverwritingData()
    {
        var repository = new JsonDeviceRepository(_filePath);

        var original = new RouterDevice(
            "D001", "Router", "192.168.1.1", 12);

        repository.Save(new List<Device> { original });

        string originalJson = File.ReadAllText(_filePath);

        var duplicate = new RouterDevice(
            "d001", "Duplicate", "192.168.1.2", 5);

        Assert.ThrowsExactly<JsonException>(() =>
            repository.Save(
                new List<Device> { original, duplicate }));

        Assert.AreEqual(
            originalJson, File.ReadAllText(_filePath));
    }

    [TestMethod]
    public void MissingStatus_ShouldThrowAndPreserveFile()
    {
        const string invalidJson = """
            [
                {
                    "DeviceType": "Router",
                    "Id": "D001",
                    "Name": "Router",
                    "IpAddress": "192.168.1.1",
                    "ConnectedClients": 12
                }
            ]
            """;

        File.WriteAllText(_filePath, invalidJson);

        byte[] originalBytes = File.ReadAllBytes(_filePath);

        var repository = new JsonDeviceRepository(_filePath);

        Assert.ThrowsExactly<JsonException>(() =>
            repository.Load());

        CollectionAssert.AreEqual(
            originalBytes,
            File.ReadAllBytes(_filePath));
    }

    [TestMethod]
    public void MissingConnectedClients_ShouldThrowAndPreserveFile()
    {
        const string invalidJson = """
            [
                {
                    "DeviceType": "Router",
                    "Id": "D001",
                    "Name": "Router",
                    "IpAddress": "192.168.1.1",
                    "Status": 0
                }
            ]
            """;

        File.WriteAllText(_filePath, invalidJson);

        byte[] originalBytes = File.ReadAllBytes(_filePath);

        var repository = new JsonDeviceRepository(_filePath);

        Assert.ThrowsExactly<JsonException>(() =>
            repository.Load());

        CollectionAssert.AreEqual(
            originalBytes,
            File.ReadAllBytes(_filePath));
    }

    [TestMethod]
    public void MissingRecordingEnabled_ShouldThrowAndPreserveFile()
    {
        const string invalidJson = """
            [
                {
                    "DeviceType": "Camera",
                    "Id": "D002",
                    "Name": "Camera",
                    "IpAddress": "192.168.1.2",
                    "Status": 0
                }
            ]
            """;

        File.WriteAllText(_filePath, invalidJson);

        byte[] originalBytes = File.ReadAllBytes(_filePath);

        var repository = new JsonDeviceRepository(_filePath);

        Assert.ThrowsExactly<JsonException>(() =>
            repository.Load());

        CollectionAssert.AreEqual(
            originalBytes,
            File.ReadAllBytes(_filePath));
    }

    [TestMethod]
    public void ZeroConnectedClients_ShouldLoadSuccessfully()
    {
        const string json = """
            [
                {
                    "DeviceType": "Router",
                    "Id": "D001",
                    "Name": "Router",
                    "IpAddress": "192.168.1.1",
                    "Status": 1,
                    "ConnectedClients": 0
                }
            ]
            """;

        File.WriteAllText(_filePath, json);

        var repository = new JsonDeviceRepository(_filePath);

        var loaded = repository.Load();

        Assert.AreEqual(1, loaded.Count);
        Assert.IsInstanceOfType<RouterDevice>(loaded[0]);

        Assert.AreEqual(
            0, ((RouterDevice)loaded[0]).ConnectedClients);
    }

    [TestMethod]
    public void DisabledRecording_ShouldLoadSuccessfully()
    {
        const string json = """
            [
                {
                    "DeviceType": "Camera",
                    "Id": "D002",
                    "Name": "Camera",
                    "IpAddress": "192.168.1.2",
                    "Status": 1,
                    "RecordingEnabled": false
                }
            ]
            """;

        File.WriteAllText(_filePath, json);

        var repository = new JsonDeviceRepository(_filePath);

        var loaded = repository.Load();

        Assert.AreEqual(1, loaded.Count);
        Assert.IsInstanceOfType<CameraDevice>(loaded[0]);

        Assert.IsFalse(
            ((CameraDevice)loaded[0]).RecordingEnabled);
    }

    [TestMethod]
    public void ExplicitZeroStatus_ShouldLoadAsOnline()
    {
        const string json = """
            [
                {
                    "DeviceType": "Router",
                    "Id": "D001",
                    "Name": "Router",
                    "IpAddress": "192.168.1.1",
                    "Status": 0,
                    "ConnectedClients": 12
                }
            ]
            """;

        File.WriteAllText(_filePath, json);

        var repository = new JsonDeviceRepository(_filePath);

        var loaded = repository.Load();

        Assert.AreEqual(1, loaded.Count);

        Assert.AreEqual(
            DeviceStatus.Online, loaded[0].Status);
    }

    [TestMethod]
    public void MixedValidAndInvalidRecords_ShouldRejectEntireFile()
    {
        const string invalidJson = """
            [
                {
                    "DeviceType": "Router",
                    "Id": "D001",
                    "Name": "Router",
                    "IpAddress": "192.168.1.1",
                    "Status": 0,
                    "ConnectedClients": 0
                },
                {
                    "DeviceType": "Camera",
                    "Id": "D002",
                    "Name": "Camera",
                    "IpAddress": "192.168.1.2",
                    "Status": 1
                }
            ]
            """;

        File.WriteAllText(_filePath, invalidJson);

        byte[] originalBytes = File.ReadAllBytes(_filePath);

        var repository = new JsonDeviceRepository(_filePath);

        Assert.ThrowsExactly<JsonException>(() =>
            repository.Load());

        CollectionAssert.AreEqual(
            originalBytes,
            File.ReadAllBytes(_filePath));
    }

    [TestMethod]
    public void EmptyJsonArray_ShouldReturnEmptyCollection()
    {
        File.WriteAllText(_filePath, "[]");

        var repository = new JsonDeviceRepository(_filePath);

        var loaded = repository.Load();

        Assert.AreEqual(0, loaded.Count);

        Assert.AreEqual(
            "[]", File.ReadAllText(_filePath));
    }
}