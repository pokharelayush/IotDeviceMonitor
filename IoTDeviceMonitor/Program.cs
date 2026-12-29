
using System;
using System.IO;
using System.Text.Json;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.UI;
using IoTDeviceMonitor.Persistence;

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

                DeviceService service =
                    new DeviceService(repository);

                ConsoleMenu menu = new ConsoleMenu(service);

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
