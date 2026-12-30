using System;
using System.IO;
using System.Text;

namespace IoTDeviceMonitor.Logging
{
    public class FileAuditLogger : IAuditLogger
    {
        private readonly string _filePath;
        private readonly object _lock = new();

        public FileAuditLogger(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "Audit log file path cannot be empty.");
            }

            _filePath = Path.GetFullPath(filePath);
        }

        public void Log(string action, string message)
        {
            if (string.IsNullOrWhiteSpace(action))
            {
                throw new ArgumentException(
                    "Audit action cannot be empty.");
            }

            string safeAction = Sanitize(action);
            string safeMessage = Sanitize(message ?? "");

            string entry =
                $"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}] " +
                $"[{safeAction}] {safeMessage}";

            lock (_lock)
            {
                string? directory =
                    Path.GetDirectoryName(_filePath);

                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.AppendAllText(
                    _filePath,
                    entry + Environment.NewLine,
                    Encoding.UTF8);
            }
        }

        // Prevent user input from creating misleading log entries.
        private static string Sanitize(string value)
        {
            return value
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Trim();
        }
    }
}