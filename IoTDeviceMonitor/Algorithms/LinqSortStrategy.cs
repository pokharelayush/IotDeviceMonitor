using System;
using System.Collections.Generic;
using System.Linq;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Algorithms
{
    public class LinqSortStrategy : IDeviceSortStrategy
    {
        public string Name => "LINQ OrderBy";

        public IReadOnlyList<Device> Sort(
            IEnumerable<Device> devices,
            Comparison<Device> comparison)
        {
            ArgumentNullException.ThrowIfNull(devices);
            ArgumentNullException.ThrowIfNull(comparison);

            // Convert the comparison delegate into a comparer
            // compatible with the built-in LINQ sorting method.
            IComparer<Device> comparer =
                Comparer<Device>.Create(comparison);

            return devices
                .OrderBy(device => device, comparer)
                .ToList()
                .AsReadOnly();
        }
    }
}