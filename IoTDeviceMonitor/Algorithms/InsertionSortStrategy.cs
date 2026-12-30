using System;
using System.Collections.Generic;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Algorithms
{
    public class InsertionSortStrategy : IDeviceSortStrategy
    {
        public string Name => "Insertion Sort";

        public IReadOnlyList<Device> Sort(
            IEnumerable<Device> devices,
            Comparison<Device> comparison)
        {
            ArgumentNullException.ThrowIfNull(devices);
            ArgumentNullException.ThrowIfNull(comparison);

            // Copy the collection to preserve its original order.
            List<Device> sortedDevices =
                new List<Device>(devices);

            // Insertion sort:
            // Best-case time complexity: O(n).
            // Average and worst-case complexity: O(n²).
            for (int i = 1; i < sortedDevices.Count; i++)
            {
                Device currentDevice = sortedDevices[i];

                int j = i - 1;

                // Shift larger elements to the right.
                while (j >= 0 &&
                    comparison(
                        sortedDevices[j],
                        currentDevice) > 0)
                {
                    sortedDevices[j + 1] =
                        sortedDevices[j];

                    j--;
                }

                // Insert the current device into its position.
                sortedDevices[j + 1] = currentDevice;
            }

            return sortedDevices.AsReadOnly();
        }
    }
}