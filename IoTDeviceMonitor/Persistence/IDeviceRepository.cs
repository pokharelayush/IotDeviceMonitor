
using System.Collections.Generic;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Persistence
{
    public interface IDeviceRepository
    {
        List<Device> Load();
        void Save(IEnumerable<Device> devices);
    }
}
