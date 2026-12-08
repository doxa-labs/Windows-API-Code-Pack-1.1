# Windows API Code Pack for .NET 10, .NET 8 and .NET Framework

Task dialogs, file and folder dialogs, taskbar progress and jump lists, shell properties, known folders, power status, sensors and language detection, from C#.

Community-maintained fork of the Microsoft Windows API Code Pack, with the latest upstream fixes. Not affiliated with Microsoft.

## Packages

| Package | What it gives you |
| :-- | :-- |
| Microsoft-Windows10-APICodePack-Core | `TaskDialog`, power and battery status, network list, application restart and recovery |
| Microsoft-Windows10-APICodePack-Shell | Common file and folder dialogs, known folders, shell objects and properties, libraries, taskbar, Explorer browser control |
| Microsoft-Windows10-APICodePack-ShellExtensions | Preview handlers and thumbnail providers in .NET |
| Microsoft-Windows10-APICodePack-Sensors | Windows Sensor API |
| Microsoft-Windows10-APICodePack-ExtendedLinguisticServices | Language detection, script detection, transliteration |

## Targets

`net10.0-windows`, `net8.0-windows` (also used by .NET 9), `net48`, `net472`, `net462`. Windows only.

## Example

```csharp
using Microsoft.WindowsAPICodePack.Dialogs;

var dialog = new CommonOpenFileDialog { IsFolderPicker = true };
if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
{
    Console.WriteLine(dialog.FileName);
}
```

## Upgrading from 1.x

Same namespaces and API. .NET Core 3.1, .NET 5, 6 and 7 are no longer targeted: stay on 1.1.8 if you cannot move to .NET 8.

More examples, release notes and the source: https://github.com/doxa-labs/Windows-API-Code-Pack-1.1
