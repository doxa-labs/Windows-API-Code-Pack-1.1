<p align="right"><b>English</b> · <a href="README.tr.md">Türkçe</a></p>

<p align="center">
  <img src="docs/images/logo.png" height="120" alt="Windows API Code Pack">
</p>

<h3 align="center">Windows API Code Pack for .NET 10, .NET 8 and .NET Framework.<br>Task dialogs, file dialogs, taskbar, shell properties and more, from C#.</h3>

<p align="center">
  <a href="https://github.com/doxa-labs/Windows-API-Code-Pack-1.1/actions/workflows/build.yml"><img src="https://github.com/doxa-labs/Windows-API-Code-Pack-1.1/actions/workflows/build.yml/badge.svg?branch=master" alt="Build"></a>
  <br>
  <a href="https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-Shell"><img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-Shell?label=NuGet&color=004880" alt="NuGet version"></a>
  <a href="https://www.nuget.org/profiles/doxa-labs"><img src="https://badgen.net/badge/downloads/150K%2B/004880" alt="Downloads of all five packages"></a>
  <img src="https://badgen.net/badge/.NET/10%20%7C%208%20%7C%204.6.2%2B/512BD4" alt=".NET 10, 8 and Framework 4.6.2+">
  <img src="https://badgen.net/badge/platform/Windows/0C447C" alt="Windows">
  <a href="LICENSE"><img src="https://badgen.net/badge/license/Microsoft%20Code%20Pack/2ea44f" alt="License"></a>
</p>

<table align="center">
  <tr>
    <td align="center" width="170"><b>5 packages</b><br><sub>take only what you use</sub></td>
    <td align="center" width="170"><b>.NET 10 and .NET 8</b><br><sub>plus .NET Framework 4.6.2 to 4.8.1</sub></td>
    <td align="center" width="170"><b>Same API</b><br><sub>drop-in for the original Code Pack</sub></td>
    <td align="center" width="170"><b>Maintained</b><br><sub>upstream fixes merged, 2.0.0 in 2026</sub></td>
  </tr>
</table>

<p align="center">
  <a href="#packages">Packages</a> ·
  <a href="#installation">Install</a> ·
  <a href="#usage">Usage</a> ·
  <a href="https://github.com/doxa-labs/Windows-API-Code-Pack-1.1/wiki"><b>Wiki</b></a> ·
  <a href="#platform-support">Platform support</a> ·
  <a href="#upgrading-from-1x">Upgrading from 1.x</a> ·
  <a href="#release-notes">Release notes</a> ·
  <a href="https://github.com/sponsors/doxa-labs">Sponsor</a>
</p>

***

### Packages

| Package | What it gives you | Version | Downloads |
| :-- | :-- | :-- | :-- |
| [Microsoft-Windows10-APICodePack-Core](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-Core) | `TaskDialog`, power and battery status, network list, application restart and recovery | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-Core?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-Core?label=&color=004880" alt=""> |
| [Microsoft-Windows10-APICodePack-Shell](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-Shell) | Common file and folder dialogs, known folders, shell objects and properties, libraries, taskbar progress and jump lists, Explorer browser control | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-Shell?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-Shell?label=&color=004880" alt=""> |
| [Microsoft-Windows10-APICodePack-ShellExtensions](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-ShellExtensions) | Write preview handlers and thumbnail providers in .NET | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-ShellExtensions?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-ShellExtensions?label=&color=004880" alt=""> |
| [Microsoft-Windows10-APICodePack-Sensors](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-Sensors) | Windows Sensor API: light, motion and other sensors | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-Sensors?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-Sensors?label=&color=004880" alt=""> |
| [Microsoft-Windows10-APICodePack-ExtendedLinguisticServices](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-ExtendedLinguisticServices) | Language detection, script detection and transliteration | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-ExtendedLinguisticServices?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-ExtendedLinguisticServices?label=&color=004880" alt=""> |

Shell, ShellExtensions, Sensors and ExtendedLinguisticServices bring in Core by themselves.

### Installation

#### .NET CLI
```
dotnet add package Microsoft-Windows10-APICodePack-Shell
```

#### NuGet Package Manager
```
Install-Package Microsoft-Windows10-APICodePack-Shell
```

Your project must target Windows: `net8.0-windows`, `net10.0-windows` or .NET Framework 4.6.2 and later.

### Usage

#### Pick a folder
```csharp
using Microsoft.WindowsAPICodePack.Dialogs;

var dialog = new CommonOpenFileDialog { IsFolderPicker = true, Title = "Pick a folder" };
if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
{
    Console.WriteLine(dialog.FileName);
}
```

#### Ask with a task dialog
```csharp
using Microsoft.WindowsAPICodePack.Dialogs;

using (var dialog = new TaskDialog())
{
    dialog.Caption = "My app";
    dialog.InstructionText = "A new version is ready";
    dialog.Text = "Install it now?";
    dialog.StandardButtons = TaskDialogStandardButtons.Yes | TaskDialogStandardButtons.No;
    if (dialog.Show() == TaskDialogResult.Yes)
    {
        // install
    }
}
```

#### Show progress on the taskbar button
```csharp
using Microsoft.WindowsAPICodePack.Taskbar;

TaskbarManager.Instance.SetProgressState(TaskbarProgressBarState.Normal);
TaskbarManager.Instance.SetProgressValue(40, 100);
```

#### Read file properties and known folders
```csharp
using Microsoft.WindowsAPICodePack.Shell;

string downloads = KnownFolders.Downloads.Path;

var photo = ShellFile.FromFilePath(@"C:\Photos\holiday.jpg");
string camera = photo.Properties.System.Photo.CameraModel.Value;
uint? width = photo.Properties.System.Image.HorizontalSize.Value;
```

#### Check the battery
```csharp
using Microsoft.WindowsAPICodePack.ApplicationServices;

if (PowerManager.IsBatteryPresent)
{
    Console.WriteLine($"Battery: {PowerManager.BatteryLifePercent}%");
}
```

The **[wiki](https://github.com/doxa-labs/Windows-API-Code-Pack-1.1/wiki)** has a guide for each area: task dialogs, file dialogs, taskbar, shell properties, power and network, sensors, language services and shell extensions.

The [samples](source/Samples) folder has a demo for each area: Explorer browser, jump lists, thumbnail toolbars, sensors, shell properties and more.

### Platform support

| Your project targets | Package uses |
| :-- | :-- |
| .NET 10 and later (`net10.0-windows`) | `net10.0-windows` |
| .NET 8 and .NET 9 (`net8.0-windows`, `net9.0-windows`) | `net8.0-windows` |
| .NET Framework 4.8 and 4.8.1 | `net48` |
| .NET Framework 4.7.2 | `net472` |
| .NET Framework 4.6.2 to 4.7.1 | `net462` |

The packages call Windows APIs, so they run on Windows only. Tested on Windows 11 with .NET 10 and .NET Framework 4.8.

### Upgrading from 1.x

- 2.0.0 has the same namespaces, types and members as 1.1.8. Update the version number and rebuild.
- .NET Core 3.1, .NET 5, .NET 6 and .NET 7 are no longer targeted, because Microsoft ended their support. Stay on 1.1.8 if you cannot move to .NET 8.
- The assemblies are strong-named with version 2.0.0.0. SDK-style .NET Framework projects create binding redirects for you.
- Coming from `Microsoft-WindowsAPICodePack-*` (the packages without "Windows10")? The namespaces are the same. Remove those packages first, so that two copies of the same assembly do not meet.

### Why this fork

Microsoft stopped working on the Windows API Code Pack in 2010. [Aybe](https://github.com/aybe/Windows-API-Code-Pack-1.1) put the source on GitHub, [contre](https://github.com/contre/Windows-API-Code-Pack-1.1) collected the open fixes and shipped .NET Core builds. This fork, maintained by [doxa-labs](https://github.com/doxa-labs), merges contre's latest fixes and adds .NET 8 and .NET 10.

This project is not affiliated with or endorsed by Microsoft. Microsoft and Windows are trademarks of the Microsoft group of companies.

### Release notes

#### v2.0.0 - December 2026
- New targets: `net10.0-windows`, `net8.0-windows`, `net462`. Removed: `netcoreapp3.1`, `net5.0-windows`, `net6.0-windows`, `net47` (`net462` covers .NET Framework 4.7).
- Merged from contre: `TaskDialog.DefaultButton` was ignored, `CommonFileDialogFilter` kept the dot in `".txt"`.
- `ExplorerBrowser.PropertyBagName` passes the .NET 10 WinForms designer analyzer (WFO1000).
- New logo, one description per package, Source Link from the .NET SDK, the original license file inside each package.
- Releases are published from GitHub Actions with NuGet Trusted Publishing.

See [CHANGELOG](CHANGELOG.md) for older versions.

### Issues

When you open an issue, write:

- what you did, with a short code sample
- what you expected
- what happened instead, with the exception text if there is one
- your .NET version and Windows version

### License

The code is released under the original [Microsoft Windows API Code Pack license](LICENSE) (retrieved from the [Web Archive](http://web.archive.org/web/20130717101016/http://archive.msdn.microsoft.com/WindowsAPICodePack/Project/License.aspx)). It lets you use, change and distribute the code in programs that run on Windows.

### Support or Contact

Visit https://github.com/doxa-labs/Windows-API-Code-Pack-1.1 or http://doxalabs.co.uk
