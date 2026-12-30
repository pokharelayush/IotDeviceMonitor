namespace IoTDeviceMonitor.Logging
{
    public interface IAuditLogger
    {
        void Log(string action, string message);
    }
}