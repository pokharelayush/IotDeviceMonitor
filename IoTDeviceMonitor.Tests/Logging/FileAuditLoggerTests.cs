using IoTDeviceMonitor.Logging;

namespace IoTDeviceMonitor.Tests.Logging;

[TestClass]
public sealed class FileAuditLoggerTests
{
    [TestMethod]
    public void Log_ShouldAppendEntriesAndSanitizeNewlines()
    {
        string directory = Path.Combine(
            Path.GetTempPath(),
            "IoTDeviceMonitorTests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(directory);

        try
        {
            string filePath = Path.Combine(
                directory, "audit.txt");

            var logger = new FileAuditLogger(filePath);

            logger.Log(
                "DEVICE_ADDED",
                "Device ID: D001");

            logger.Log(
                "STATUS_UPDATED",
                "D001 changed\nfrom Offline to Online");

            Assert.IsTrue(File.Exists(filePath));

            string[] lines = File.ReadAllLines(filePath);

            Assert.AreEqual(2, lines.Length);

            Assert.IsTrue(
                lines[0].Contains("[DEVICE_ADDED]"));

            Assert.IsTrue(
                lines[0].Contains("Device ID: D001"));

            Assert.IsTrue(
                lines[1].Contains("[STATUS_UPDATED]"));

            Assert.IsTrue(
                lines[1].Contains(
                    "D001 changed from Offline to Online"));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}