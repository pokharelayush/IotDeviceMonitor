using IoTDeviceMonitor.Logging;

namespace IoTDeviceMonitor.Tests.TestDoubles;

public sealed class FakeAuditLogger : IAuditLogger
{
    public List<(string Action, string Message)> Entries
        { get; } = new();

    public void Log(string action, string message)
    {
        Entries.Add((action, message));
    }
}