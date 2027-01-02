using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Tests.Models;

[TestClass]
public sealed class IpAddressValidationTests
{
    [TestMethod]
    [DataRow("192.168.1.1")]
    [DataRow("0.0.0.0")]
    [DataRow("255.255.255.255")]
    [DataRow("127.0.0.1")]
    [DataRow("::1")]
    [DataRow("::")]
    [DataRow("2001:db8::1")]
    [DataRow("::ffff:192.168.1.1")]
    public void ValidIpAddress_ShouldBeAccepted(string address)
    {
        Assert.IsTrue(Device.IsValidIpAddress(address));

        var device = new RouterDevice(
            "D001", "Router", address, 0);

        Assert.AreEqual(address, device.IpAddress);
    }

    [TestMethod]
    [DataRow("123")]
    [DataRow("127.1")]
    [DataRow("192.168.1")]
    [DataRow("0x7f000001")]
    [DataRow("192.168.001.1")]
    [DataRow("256.168.1.1")]
    [DataRow("192.168.1.999")]
    [DataRow("192.168.1.1.1")]
    [DataRow("192.168..1")]
    [DataRow(" 192.168.1.1")]
    [DataRow("192.168.1.1 ")]
    [DataRow("2001:::1")]
    [DataRow("[::1]")]
    [DataRow("fe80::1%3")]
    [DataRow("localhost")]
    [DataRow("")]
    public void InvalidIpAddress_ShouldBeRejected(string address)
    {
        Assert.IsFalse(Device.IsValidIpAddress(address));

        Assert.ThrowsExactly<ArgumentException>(() =>
            new RouterDevice("D001", "Router", address, 0));
    }
}
