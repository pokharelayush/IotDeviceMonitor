using System;
using System.IO;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Reporting
{
    public class CsvReportExporter : IReportExporter
    {
        public void Export(
            DeviceHealthReport report,
            IEnumerable<Device> devices,
            string filePath)
        {
            ArgumentNullException.ThrowIfNull(report);
            ArgumentNullException.ThrowIfNull(devices);

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "Report file path cannot be empty.");
            }

            string fullPath = Path.GetFullPath(filePath);

            string directory =
                Path.GetDirectoryName(fullPath)
                ?? throw new IOException(
                    "Unable to determine the report directory.");

            Directory.CreateDirectory(directory);

            // Use the same directory so replacement does not
            // require moving the file across file systems.
            string temporaryPath = Path.Combine(
                directory,
                Path.GetFileName(fullPath) + "." +
                Guid.NewGuid().ToString("N") + ".tmp");

            try
            {
                using (FileStream stream = new FileStream(
                    temporaryPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    using (StreamWriter writer = new StreamWriter(
                        stream,
                        new UTF8Encoding(true),
                        1024,
                        leaveOpen: true))
                    {
                        WriteReport(writer, report, devices);
                        writer.Flush();
                    }

                    stream.Flush(flushToDisk: true);
                }

                // Replace the destination only after the
                // complete report has been written successfully.
                File.Move(
                    temporaryPath,
                    fullPath,
                    overwrite: true);
            }
            finally
            {
                TryDeleteTemporaryFile(temporaryPath);
            }
        }

        private static void WriteReport(
            StreamWriter writer,
            DeviceHealthReport report,
            IEnumerable<Device> devices)
        {
            WriteRow(writer, "IoT Device Health Report");

            WriteRow(
                writer,
                "Generated At",
                DateTimeOffset.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss zzz",
                    CultureInfo.InvariantCulture));

            writer.WriteLine();

            WriteRow(
                writer,
                "Status",
                "Device Count",
                "Percentage");

            WriteRow(
                writer,
                "Total",
                report.TotalDevices.ToString(
                    CultureInfo.InvariantCulture),
                report.TotalDevices == 0 ? "0.00" : "100.00");

            WriteRow(
                writer,
                "Online",
                report.OnlineDevices.ToString(
                    CultureInfo.InvariantCulture),
                FormatPercentage(report.OnlinePercentage));

            WriteRow(
                writer,
                "Offline",
                report.OfflineDevices.ToString(
                    CultureInfo.InvariantCulture),
                FormatPercentage(report.OfflinePercentage));

            WriteRow(
                writer,
                "Maintenance",
                report.MaintenanceDevices.ToString(
                    CultureInfo.InvariantCulture),
                FormatPercentage(report.MaintenancePercentage));

            writer.WriteLine();

            WriteRow(
                writer,
                "Device ID",
                "Device Name",
                "IP Address",
                "Status",
                "Device Type",
                "Device Details");

            foreach (Device device in devices)
            {
                WriteRow(
                    writer,
                    device.Id,
                    device.Name,
                    device.IpAddress,
                    device.Status.ToString(),
                    device.GetType().Name,
                    device.GetDeviceDetails());
            }
        }

        private static void TryDeleteTemporaryFile(
            string temporaryPath)
        {
            try
            {
                File.Delete(temporaryPath);
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine(
                    $"Temporary report cleanup warning: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine(
                    $"Temporary report cleanup warning: {ex.Message}");
            }
        }

        private static string FormatPercentage(double value)
        {
            return value.ToString(
                "F2", CultureInfo.InvariantCulture);
        }

        private static void WriteRow(
            StreamWriter writer,
            params string[] values)
        {
            string[] escapedValues =
                Array.ConvertAll(values, EscapeCsv);

            writer.WriteLine(
                string.Join(",", escapedValues));
        }

        // Escape quotes and protect spreadsheet applications
        // against formula injection from user-entered values.
        private static string EscapeCsv(string value)
        {
            value ??= "";

            string trimmed = value.TrimStart();

            if (trimmed.Length > 0 &&
                (trimmed[0] == '=' ||
                 trimmed[0] == '+' ||
                 trimmed[0] == '-' ||
                 trimmed[0] == '@'))
            {
                value = "'" + value;
            }

            if (value.StartsWith("\t") ||
                value.StartsWith("\r") ||
                value.StartsWith("\n"))
            {
                value = "'" + value;
            }

            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }
    }
}