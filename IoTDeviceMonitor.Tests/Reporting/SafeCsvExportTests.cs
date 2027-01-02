using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Reporting;

namespace IoTDeviceMonitor.Tests.Reporting;

[TestClass]
public sealed class SafeCsvExportTests
{
    private string _directory = null!;
    private string _filePath = null!;

    [TestInitialize]
    public void Setup()
    {
        _directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_directory);

        _filePath = Path.Combine(
            _directory, "health_report.csv");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, true);
        }
    }

    [TestMethod]
    public void SuccessfulExport_ShouldReplaceExistingReport()
    {
        File.WriteAllText(_filePath, "Previous report");

        var exporter = new CsvReportExporter();
        var report = new DeviceHealthReport(0, 0, 0, 0);

        exporter.Export(
            report, Array.Empty<Device>(), _filePath);

        string content = File.ReadAllText(_filePath);

        StringAssert.Contains(
            content, "IoT Device Health Report");

        Assert.IsFalse(content.Contains("Previous report"));
        Assert.AreEqual(
            0, Directory.GetFiles(_directory, "*.tmp").Length);
    }

    [TestMethod]
    public void FailedExport_ShouldPreserveExistingReport()
    {
        File.WriteAllText(_filePath, "Previous report");

        byte[] original = File.ReadAllBytes(_filePath);

        var exporter = new CsvReportExporter();
        var report = new DeviceHealthReport(2, 0, 2, 0);

        Assert.ThrowsExactly<IOException>(() =>
            exporter.Export(
                report, FailingDevices(), _filePath));

        CollectionAssert.AreEqual(
            original, File.ReadAllBytes(_filePath));

        Assert.AreEqual(
            0, Directory.GetFiles(_directory, "*.tmp").Length);
    }

    [TestMethod]
    public void FailedFirstExport_ShouldNotCreatePartialReport()
    {
        var exporter = new CsvReportExporter();
        var report = new DeviceHealthReport(2, 0, 2, 0);

        Assert.ThrowsExactly<IOException>(() =>
            exporter.Export(
                report, FailingDevices(), _filePath));

        Assert.IsFalse(File.Exists(_filePath));

        Assert.AreEqual(
            0, Directory.GetFiles(_directory, "*.tmp").Length);
    }

    [TestMethod]
    public void LockedDestination_ShouldPreserveExistingReport()
    {
        File.WriteAllText(_filePath, "Previous report");

        byte[] original = File.ReadAllBytes(_filePath);

        var exporter = new CsvReportExporter();
        var report = new DeviceHealthReport(0, 0, 0, 0);

        using (var lockedFile = new FileStream(
            _filePath,
            FileMode.Open,
            FileAccess.ReadWrite,
            FileShare.None))
        {
            Exception? failure = null;

            try
            {
                exporter.Export(
                    report,
                    Array.Empty<Device>(),
                    _filePath);
            }
            catch (Exception ex)
            {
                failure = ex;
            }

            Assert.IsTrue(
                failure is IOException or UnauthorizedAccessException,
                "Replacing a locked report must fail with a file-access exception.");
        }

        CollectionAssert.AreEqual(
            original, File.ReadAllBytes(_filePath));

        Assert.AreEqual(
            0, Directory.GetFiles(_directory, "*.tmp").Length);
    }

    private static IEnumerable<Device> FailingDevices()
    {
        yield return new RouterDevice(
            "D001", "Office Router", "192.168.1.1", 5);

        throw new IOException(
            "Simulated failure during report generation.");
    }
}
