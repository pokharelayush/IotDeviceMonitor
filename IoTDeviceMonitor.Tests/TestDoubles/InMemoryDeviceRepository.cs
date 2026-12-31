using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Persistence;

namespace IoTDeviceMonitor.Tests.TestDoubles;

public sealed class InMemoryDeviceRepository : IDeviceRepository
{
    private List<Device> _devices = new();

    public int SaveCount { get; private set; }

    public List<Device> Load()
    {
        return new List<Device>(_devices);
    }

    public void Save(IEnumerable<Device> devices)
    {
        _devices = devices.ToList();
        SaveCount++;
    }
}