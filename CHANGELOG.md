### Unreleased  
**Core 2.0.1**  
**Shell 2.0.1**  
**ShellExtensions 2.0.1**  
**Sensors 2.0.1**  
**ExtendedLinguisticServices 2.0.1**  
- Build without warnings: 140 warnings (43 distinct) fixed, no change in behavior
- Code Access Security attributes and calls compile only for .NET Framework, where they still apply
- Serialization constructors are marked obsolete on .NET 8+ (SYSLIB0051), like the .NET base exceptions
- Remove dead code that the compiler flagged as always true or always false
- Fix misplaced XML doc comments, remove 75 leftover "Unmerged change" comment blocks

### 2026-12-08  
**Core 2.0.0**  
**Shell 2.0.0**  
**ShellExtensions 2.0.0**  
**Sensors 2.0.0**  
**ExtendedLinguisticServices 2.0.0**  
- Target `net10.0-windows`, `net8.0-windows`, `net462`, `net472`, `net48`. Removed `netcoreapp3.1`, `net5.0-windows`, `net6.0-windows` and `net47` (`net462` covers .NET Framework 4.7)
- Merge contre/Windows-API-Code-Pack-1.1: fix TaskDialog.DefaultButton being ignored, fix CommonFileDialogFilter keeping the first dot of an extension
- ExplorerBrowser.PropertyBagName: pass the .NET 10 WinForms designer analyzer (WFO1000)
- Ship the original license file in each package (the packages said MIT before)
- New logo, one description per package, Source Link from the .NET SDK, repository moved from bau-global to doxa-labs
- Publish from GitHub Actions with NuGet Trusted Publishing

### 2022-07-11  
**Core 1.1.8**  
**Shell 1.1.8**  
**ShellExtensions 1.1.8**  
**Sensors 1.1.8**  
**ExtendedLinguisticServices 1.1.8**  
- Add .NET Framework 4.7 and 4.7.2 targets

### 2022-06-14  
**Core 1.1.7**  
**Shell 1.1.7**  
**ShellExtensions 1.1.7**  
**Sensors 1.1.7**  
**ExtendedLinguisticServices 1.1.7**  
- Add .NET 6.0 (Windows only)
- Fix the ExtendedLinguisticServices package id

### 2023-06-11 (upstream: contre/Windows-API-Code-Pack-1.1, Microsoft-WindowsAPICodePack-* packages)  
**Core 1.1.5**  
**Shell 1.1.5**  
**ShellExtensions 1.1.5**  
**Sensors 1.1.5**  
**ExtendedLinguisticServices 1.1.5**  
- Fix TaskDialog.DefaultButton property is ignored
- remove first dot in extension
- update list of available target frameworks

### 2022-06-14  
**Core 1.1.6**  
**Shell 1.1.6**  
**ShellExtensions 1.1.6**  
**Sensors 1.1.6**  
**ExtendedLinguisticServices 1.1.6**  
- Switch from MD-5 to FNV-1a for hashcode implementation
- Added .NET 5.0 (Windows only)

### 2018-06-19  
**Core 1.1.3.3**  
**Shell 1.1.3.3**  
**ShellExtensions 1.1.3.3**  
**Sensors 1.1.3.3**  
**ExtendedLinguisticServices 1.1.3.3**  
- Retarget to .NET 4.5.2 instead of .NET 4.6.2. This is the oldest version of the .NET framework that is still under support.

### 2018-02-28  
**Core 1.1.3.2**  
**Shell 1.1.3.2**  
**ShellExtensions 1.1.3.2**  
**Sensors 1.1.3.2**  
**ExtendedLinguisticServices 1.1.3.2**  
- Fix dependencies between the packages

### 2018-02-27  
**Core 1.1.3.1**  
**Shell 1.1.3**  
**ShellExtensions 1.1.3**  
**Sensors 1.1.3**  
**ExtendedLinguisticServices 1.1.3**  
- Fix Enabled property not working properly #1
- Fixed marshaling errors and memory leaks with TaskDialogButton's #2
- Fix a bug where a ShellLink was not properly created #3
- Remove the border on the ExplorerBrowser control #4
- Fix the implementation of the property CheckSelect #5
- Fixed comctl32.dll version 6 problem. Added default button selector to TaskDialog, Signed the assemblies #6
- Fix Command link description display bug. #7
- Fixed bug in normalizing value of itemType variable. #8
- Fix NullReferenceException when setting label.Text while the dialog is open #9
- Fixed the pointer size to ensure proper memory access #10
- Fixes for NativeTaskDialog aybe#29
- Revert "Return correct value when closing". See aybe#41 for details #12

### 02/01/2016  
**Core 1.1.2**  
- TaskDialog icons were visible only when defined in Opened event
- TaskDialog custom/hyperlink button not closing dialog from within Click event
