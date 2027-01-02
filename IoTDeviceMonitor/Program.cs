using System;
using System.IO;
using System.Text.Json;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.UI;
using IoTDeviceMonitor.Persistence;
using IoTDeviceMonitor.Logging;
using IoTDeviceMonitor.Reporting;
using IoTDeviceMonitor.Algorithms;

namespace IoTDeviceMonitor
{
    internal class Program
    {
        static int Main(string[] args)
        {
            try
            {
                string deviceFilePath =
                    Path.GetFullPath("devices.json");

                string lockFilePath =
                    deviceFilePath + ".lock";

                // Hold an exclusive lock for the entire session.
                // This prevents concurrent application instances
                // from overwriting each other's device records.
                using FileStream sessionLock = AcquireSessionLock(
                    lockFilePath);

                IDeviceRepository repository =
                    new JsonDeviceRepository(deviceFilePath);

                IAuditLogger auditLogger =
                    new FileAuditLogger("audit.txt");

                IReportExporter reportExporter =
                    new CsvReportExporter();

                // Configure the default sorting strategy.
                IDeviceSortStrategy sortStrategy =
                    new InsertionSortStrategy();

                DeviceService service =
                    new DeviceService(
                        repository,
                        auditLogger,
                        sortStrategy);

                ConsoleMenu menu = new ConsoleMenu(
                    service,
                    auditLogger,
                    reportExporter);

                menu.Run();

                return 0;
            }
            catch (SessionLockException ex)
            {
                Console.Error.WriteLine(
                    "Application already running: " + ex.Message);

                return 2;
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine(
                    "File error: " + ex.Message);

                return 1;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine(
                    "Access error: " + ex.Message);

                return 1;
            }
            catch (JsonException ex)
            {
                Console.Error.WriteLine(
                    "JSON error: " + ex.Message);

                return 1;
            }
            catch (ArgumentException ex)
            {
                Console.Error.WriteLine(
                    "Data error: " + ex.Message);

                return 1;
            }
        }

        private static FileStream AcquireSessionLock(
            string lockFilePath)
        {
            try
            {
                return new FileStream(
                    lockFilePath,
                    FileMode.OpenOrCreate,
                    FileAccess.ReadWrite,
                    FileShare.None);
            }
            catch (IOException ex) when (
                (ex.HResult & 0xFFFF) == 32 ||
                (ex.HResult & 0xFFFF) == 33)
            {
                throw new SessionLockException(
                    "Another process is using the device database. " +
                    "Close that instance before starting another.",
                    ex);
            }
        }

        private sealed class SessionLockException : Exception
        {
            public SessionLockException(
                string message,
                Exception innerException)
                : base(message, innerException)
            {
            }
        }
    }
}