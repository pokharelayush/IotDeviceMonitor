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
        static void Main(string[] args)
        {
            try
            {
                IDeviceRepository repository =
                    new JsonDeviceRepository("devices.json");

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
            }
            catch (IOException ex)
            {
                Console.WriteLine("File error: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Access error: " + ex.Message);
            }
            catch (JsonException ex)
            {
                Console.WriteLine("JSON error: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Data error: " + ex.Message);
            }
        }
    }
}