# IoT Device Monitor

A C# console application for maintaining a local inventory of routers, cameras, sensors and generic IoT devices. Operators register devices, record status changes and export a health report. Status is entered manually, so the report reflects the last saved observations.

The CET2007 project demonstrates how a single inventory can support different device types, interchangeable sorting algorithms and recovery from failed saves.

[Getting started](#getting-started) · [Menu](#console-menu) · [Storage](#storage-and-recovery) · [Tests](#automated-tests) · [UML](#uml-diagrams)

## Getting started

Both projects target **.NET 8** (`net8.0`). Install an SDK that can build .NET 8 projects and the .NET 8 runtime. The application uses the .NET libraries, including LINQ and `System.Text.Json`. The test project uses MSTest 4.5.2. The first restore needs access to NuGet or a populated package cache.

### Visual Studio 2026

1. In Visual Studio Installer, select **.NET desktop development** and check that the .NET 8 SDK and runtime are available.
2. Open [IoTDeviceMonitor.sln](IoTDeviceMonitor.sln) and allow package restore to finish.
3. In Solution Explorer, right-click **IoTDeviceMonitor** and select **Set as Startup Project**.
4. Select **Debug** or **Release**, then **Build → Build Solution**.
5. Check the working directory in the project's debug profile. Choose an empty writable folder for a trial run. Use **Ctrl+F5** to run or **F5** to debug.

### Command line

Run these commands from the directory containing the solution.

```powershell
dotnet restore IoTDeviceMonitor.sln
dotnet build IoTDeviceMonitor.sln -c Debug
dotnet build IoTDeviceMonitor.sln -c Release
```

For an isolated first run, launch the built application from a new directory. PowerShell prints the folder so you can return to the same inventory later.

```powershell
$app = (Resolve-Path ./IoTDeviceMonitor/bin/Release/net8.0/IoTDeviceMonitor.dll).Path
$demo = New-Item -ItemType Directory -Path (Join-Path $env:TEMP ([guid]::NewGuid().ToString()))
Push-Location $demo.FullName
try {
    Get-Location
    dotnet $app
} finally {
    Pop-Location
}
```

To reopen an existing inventory, run `dotnet $app` from its directory in the same PowerShell session. **The process working directory determines which files the application reads and writes.** Launching from a different directory can make an existing inventory appear empty.

## Console menu

| Key | Action | What to expect |
| --- | --- | --- |
| 1 | Add device | Choose a type, enter a unique ID, name and IP address, then supply the type-specific value. New devices start Offline. |
| 2 | View all devices | Show common fields and type-specific details in registration order. |
| 3 | Search device | Enter an exact ID. The search ignores surrounding whitespace and letter case. |
| 4 | Update device status | Enter the ID, then choose 0 Online, 1 Offline or 2 Maintenance. |
| 5 | Sort devices | Choose 1 insertion sort, 2 LINQ or 3 keep current. Then choose 1 ID, 2 name or 3 status. |
| 6 | Device health report | Show the total and each status count and percentage. An empty inventory gives zero percentages. |
| 7 | Export health report to CSV | Write the summary and individual devices to `health_report.csv` and display its path. |
| 0 | Exit | End the session and release the database lock. |

**Try it in the empty folder.** Select 1, then 1 for a router. Enter `R101`, `Lab Router`, `192.0.2.10` and `0` connected clients. Use option 4 to set `R101` to 0 (Online). Option 6 should show one online device and 100% online. Export with 7, then exit with 0.

## Storage and recovery

| File | Behaviour |
| --- | --- |
| `devices.json` | Loaded at startup. A missing file starts an empty inventory. Each successful registration or status change saves the full collection. |
| `devices.json.lock` | Held open with `FileShare.None` throughout the session. The file may remain after exit. The open handle enforces exclusivity. |
| `audit.txt` | Appends timestamped actions and messages, including validation and save failures. Embedded line breaks are replaced with spaces. |
| `health_report.csv` | Replaced on export. Includes a timestamp, summary percentages and device rows in registration order. The exporter quotes fields, doubles embedded quotes and prefixes potentially formula-like values with an apostrophe. |

### Validation and JSON format

[Device](IoTDeviceMonitor/Models/Device.cs) trims IDs and names and rejects blanks. IPv4 requires four decimal octets from 0 to 255 without leading zeros. IPv6 supports compressed addresses and applies the same IPv4 rules to dotted suffixes. Surrounding whitespace, brackets and scope identifiers are rejected.

[JsonDeviceRepository](IoTDeviceMonitor/Persistence/JsonDeviceRepository.cs) expects an array of objects. Each requires `DeviceType`, `Id`, `Name`, `IpAddress`, numeric `Status` and the corresponding field below. Property names are case-sensitive.

| DeviceType | Required field | Accepted value |
| --- | --- | --- |
| Router | `ConnectedClients` | Non-negative integer |
| Camera | `RecordingEnabled` | Boolean, entered as Y or N in the menu |
| Sensor | `MeasurementType` | Non-blank text |
| Generic | `Description` | Non-blank text |

Structural checks distinguish a missing property from a valid `0` or `false`. Empty files, malformed JSON, duplicate property names, unknown device types, invalid statuses and duplicate IDs fail loading. Startup leaves rejected files in place. Back up the file before correcting it.

### Failure handling

- **Persistence.** JSON saves and CSV exports write a unique temporary file in the destination directory, flush it to disk, then move it over the target. This preserves the previous file if writing fails before replacement. Cleanup runs in a `finally` block and reports cleanup failures.
- **Rollback.** If saving fails, [DeviceService](IoTDeviceMonitor/Services/DeviceService.cs) removes a newly added device or restores its previous status, attempts to log `SAVE_FAILED` and rethrows. The menu reports handled validation, file, access and JSON errors and returns to the prompt.
- **Audit failures.** An I/O or access error while logging produces a warning on standard error. A successful save remains in effect.
- **Concurrent access.** [Program](IoTDeviceMonitor/Program.cs) acquires the companion lock before loading data. If another instance holds it, close that instance before retrying.

| Exit code | Meaning |
| --- | --- |
| 0 | Normal menu exit or end of input at the main menu |
| 1 | File, access, JSON or argument error reaching the top-level handler |
| 2 | Recognised Windows sharing or lock violation when opening the session lock |

## Architecture

```text
IoTDeviceMonitor.sln
IoTDeviceMonitor/
  Program.cs       Startup, session lock and dependency wiring
  Models/          Device hierarchy, status and health report
  Services/        Inventory operations and rollback
  Algorithms/      Sorting contract and implementations
  Persistence/     Repository contract and JSON storage
  Logging/         Audit contract and TXT output
  Reporting/       Export contract and CSV writer
  UI/              Console menu and input handling
IoTDeviceMonitor.Tests/
  TestDoubles/     Repository and logger substitutes
docs/uml/          Editable diagrams and SVG exports
```

### Object model and design choices

- **Abstraction and inheritance.** The abstract `Device` class defines shared identity, address and status. [Router, camera, sensor and generic devices](IoTDeviceMonitor/Models/) inherit these rules and validate their own fields.
- **Polymorphism.** The service stores all four types in one `List<Device>`. The menu and CSV exporter call `GetDeviceDetails()` on each device, dispatching to its concrete implementation.
- **Encapsulation.** Device properties have private setters. `UpdateStatus` checks enum values. The service exposes read-only collection views and coordinates persistence when the menu requests a change.
- **Repository.** [IDeviceRepository](IoTDeviceMonitor/Persistence/IDeviceRepository.cs) separates loading and saving from inventory rules. Injecting a failing repository lets tests exercise rollback without risking a live inventory.
- **Strategy.** [IDeviceSortStrategy](IoTDeviceMonitor/Algorithms/IDeviceSortStrategy.cs) accepts the collection and a comparison delegate. The service defines ordering once and can switch algorithms at runtime without duplicating comparison rules.
- **Dependency wiring.** Startup supplies the repository, audit logger and initial insertion sort strategy to the service. The menu receives the service, logger and report exporter. [IAuditLogger](IoTDeviceMonitor/Logging/IAuditLogger.cs) and [IReportExporter](IoTDeviceMonitor/Reporting/IReportExporter.cs) isolate file formatting from the menu.

### Searching and sorting

For *n* devices, the estimates below treat one comparison as constant cost. Longer IDs and names can increase comparison time. These are algorithmic estimates, excluding logging and file I/O.

| Operation | How it works | Time | Extra space |
| --- | --- | --- | --- |
| Linear ID search | Scan until the first match. Registration reuses this check to reject duplicates. | O(1) best, O(n) worst | O(1) relative to device count |
| [Insertion sort](IoTDeviceMonitor/Algorithms/InsertionSortStrategy.cs) | Copy the list and shift larger entries right to insert each item. | O(n) best, O(n²) average and worst | O(n) including the copy |
| [LINQ OrderBy](IoTDeviceMonitor/Algorithms/LinqSortStrategy.cs) | Adapt the comparison with `Comparer<Device>.Create`, order the sequence and materialise it with `ToList()`. | Typically O(n log n) | O(n) |

Both strategies return a read-only sorted copy. IDs and names use ordinal case-insensitive comparisons. Status order is Online, Offline, Maintenance, with ID as the tie-breaker. To compare results, use **5 → 1 → 3** and **5 → 2 → 3**. Option 2 on the main menu still shows registration order.

## Automated tests

From the solution directory, run both configurations.

```powershell
dotnet test IoTDeviceMonitor.sln -c Debug
dotnet test IoTDeviceMonitor.sln -c Release
```

In Visual Studio, select the configuration, build the solution, then open **Test → Test Explorer** and choose **Run All**. Repeat for the other configuration.

Results verified on an isolated checkout of application revision `a57556a` using the .NET 11.0.101 SDK targeting .NET 8.

| Configuration | Passed | Failed | Skipped |
| --- | ---: | ---: | ---: |
| Debug | 78 | 0 | 0 |
| Release | 78 | 0 | 0 |

The [MSTest project](IoTDeviceMonitor.Tests/) exercises model validation and polymorphism, sorting strategies and service integration, health calculations, rollback, JSON handling, logging and CSV export. Both rows represent the same suite.

## Known limitations

- **JSON property order matters.** Keep `DeviceType` first in each object. The .NET 8 polymorphic deserialiser can reject a record with a later discriminator even when the structural checks find every required property.
- **Status is manual.** The application does not discover devices, poll endpoints or verify connectivity.
- **Local storage.** The inventory is loaded into memory and rewritten in full after changes. The companion lock coordinates cooperating instances only. External editors can bypass it.
- **Read-only views are shallow.** Device objects remain mutable. Call `DeviceService.UpdateDeviceStatus` for persistence, audit and rollback.
- **Audit logging is best effort.** A missing audit entry is possible after a successful operation if the log is unavailable.

## UML diagrams

Open the SVGs at full size for readable labels. The [editable sources](docs/uml/) use diagrams.net for the class diagram and PlantUML for the sequences.

| Diagram | Vector view | Editable source |
| --- | --- | --- |
| Application classes and dependencies | [Class diagram](docs/uml/01-Application-Class-Diagram.svg) | [Draw.io](docs/uml/01-Application-Class-Diagram.drawio) |
| Failed save and status restoration | [Rollback sequence](docs/uml/02-Status-Update-Rollback.svg) | [PlantUML](docs/uml/02-Status-Update-Rollback.puml) |
| Successful device registration | [Registration sequence](docs/uml/03-Successful-Device-Registration.svg) | [PlantUML](docs/uml/03-Successful-Device-Registration.puml) |
| Runtime algorithm selection | [Sorting sequence](docs/uml/04-Runtime-Sorting-Strategy.svg) | [PlantUML](docs/uml/04-Runtime-Sorting-Strategy.puml) |

![Application class diagram showing the device hierarchy, service and infrastructure interfaces](docs/uml/01-Application-Class-Diagram.svg)
