using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Tests.Models;

[TestClass]
public sealed class DevicePolymorphismTests
{
    [TestMethod]
    public void Router_ShouldReturnRouterDetails()
    {
        Device device = new RouterDevice(
            "D001", "Router", "192.168.1.1", 12);

        Assert.AreEqual(
            "Type: Router | Connected clients: 12",
            device.GetDeviceDetails());
    }

    [TestMethod]
    public void Camera_ShouldReturnCameraDetails()
    {
        Device device = new CameraDevice(
            "D002", "Camera", "192.168.1.2", true);

        Assert.AreEqual(
            "Type: Camera | Recording: Enabled",
            device.GetDeviceDetails());
    }

    [TestMethod]
    public void Sensor_ShouldReturnSensorDetails()
    {
        Device device = new SensorDevice(
            "D003", "Sensor", "192.168.1.3", "Temperature");

        Assert.AreEqual(
            "Type: Sensor | Measurement: Temperature",
            device.GetDeviceDetails());
    }

    [TestMethod]
    public void GenericDevice_ShouldReturnGenericDetails()
    {
        Device device = new GenericDevice(
            "D004", "Smart Light", "192.168.1.4",
            "Office Lighting");

        Assert.AreEqual(
            "Type: Generic | Description: Office Lighting",
            device.GetDeviceDetails());
    }
}