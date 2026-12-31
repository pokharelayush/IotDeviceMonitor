using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Persistence;

namespace IoTDeviceMonitor.Tests.TestDoubles;

public sealed class FailingDeviceRepository : IDeviceRepository
{
    private readonly List<Device> _devices;

    public FailingDeviceRepository(
        IEnumerable<Device>? devices = null)
    {
        _devices = devices?.ToList() ?? new List<Device>();
    }

    public List<Device> Load()
    {
        return new List<Device>(_devices);
    }

    public void Save(IEnumerable<Device> devices)
    {
        throw new IOException("Simulated persistence failure.");
    }
}