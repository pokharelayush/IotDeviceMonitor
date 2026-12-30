namespace IoTDeviceMonitor.Models
{
    public class CameraDevice : Device
    {
        public bool RecordingEnabled { get; private set; }

        public CameraDevice(
            string id,
            string name,
            string ipAddress,
            bool recordingEnabled)
            : base(id, name, ipAddress)
        {
            RecordingEnabled = recordingEnabled;
        }

        public override string GetDeviceDetails()
        {
            string recordingStatus = RecordingEnabled
                ? "Enabled"
                : "Disabled";

            return $"Type: Camera | Recording: {recordingStatus}";
        }
    }
}