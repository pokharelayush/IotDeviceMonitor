
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.UI;

namespace IoTDeviceMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeviceService service = new DeviceService();
            ConsoleMenu menu = new ConsoleMenu(service);

            menu.Run();
        }
    }
}
