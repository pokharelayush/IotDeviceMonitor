using System;
using System.Collections.Generic;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Algorithms
{
    public interface IDeviceSortStrategy
    {
        string Name { get; }

        IReadOnlyList<Device> Sort(
            IEnumerable<Device> devices,
            Comparison<Device> comparison);
    }
}