<p align="right"><a href="README.md">English</a> · <b>Türkçe</b></p>

<p align="center">
  <img src="docs/images/logo.png" height="120" alt="Windows API Code Pack">
</p>

<h3 align="center">.NET 10, .NET 8 ve .NET Framework için Windows API Code Pack.<br>Task dialog, dosya seçici, görev çubuğu, shell özellikleri ve fazlası, C#'tan.</h3>

<p align="center">
  <a href="https://github.com/doxa-labs/Windows-API-Code-Pack-1.1/actions/workflows/build.yml"><img src="https://github.com/doxa-labs/Windows-API-Code-Pack-1.1/actions/workflows/build.yml/badge.svg?branch=master" alt="Build"></a>
  <br>
  <a href="https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-Shell"><img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-Shell?label=NuGet&color=004880" alt="NuGet sürümü"></a>
  <a href="https://www.nuget.org/profiles/doxa-labs"><img src="https://badgen.net/badge/indirme/150B%2B/004880" alt="Beş paketin toplam indirmesi"></a>
  <img src="https://badgen.net/badge/.NET/10%20%7C%208%20%7C%204.6.2%2B/512BD4" alt=".NET 10, 8 ve Framework 4.6.2+">
  <img src="https://badgen.net/badge/platform/Windows/0C447C" alt="Windows">
  <a href="LICENSE"><img src="https://badgen.net/badge/lisans/Microsoft%20Code%20Pack/2ea44f" alt="Lisans"></a>
</p>

<table align="center">
  <tr>
    <td align="center" width="170"><b>5 paket</b><br><sub>yalnız kullandığını ekle</sub></td>
    <td align="center" width="170"><b>.NET 10 ve .NET 8</b><br><sub>ve .NET Framework 4.6.2 - 4.8.1</sub></td>
    <td align="center" width="170"><b>Aynı API</b><br><sub>orijinal Code Pack'in yerine geçer</sub></td>
    <td align="center" width="170"><b>Bakımı sürüyor</b><br><sub>upstream düzeltmeleri dahil, 2026'da 2.0.0</sub></td>
  </tr>
</table>

<p align="center">
  <a href="#paketler">Paketler</a> ·
  <a href="#kurulum">Kurulum</a> ·
  <a href="#kullanım">Kullanım</a> ·
  <a href="https://github.com/doxa-labs/Windows-API-Code-Pack-1.1/wiki"><b>Wiki</b></a> ·
  <a href="#platform-desteği">Platform desteği</a> ·
  <a href="#1x-sürümünden-geçiş">1.x'ten geçiş</a> ·
  <a href="#sürüm-notları">Sürüm notları</a> ·
  <a href="https://github.com/sponsors/doxa-labs">Destek ol</a>
</p>

***

### Paketler

| Paket | Ne verir | Sürüm | İndirme |
| :-- | :-- | :-- | :-- |
| [Microsoft-Windows10-APICodePack-Core](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-Core) | `TaskDialog`, güç ve pil durumu, ağ listesi, uygulama yeniden başlatma ve kurtarma | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-Core?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-Core?label=&color=004880" alt=""> |
| [Microsoft-Windows10-APICodePack-Shell](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-Shell) | Dosya ve klasör seçiciler, bilinen klasörler, shell nesneleri ve özellikleri, kitaplıklar, görev çubuğunda ilerleme ve jump list, Explorer browser kontrolü | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-Shell?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-Shell?label=&color=004880" alt=""> |
| [Microsoft-Windows10-APICodePack-ShellExtensions](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-ShellExtensions) | .NET ile önizleme ve küçük resim (thumbnail) eklentisi yazma | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-ShellExtensions?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-ShellExtensions?label=&color=004880" alt=""> |
| [Microsoft-Windows10-APICodePack-Sensors](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-Sensors) | Windows Sensor API: ışık, hareket ve diğer sensörler | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-Sensors?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-Sensors?label=&color=004880" alt=""> |
| [Microsoft-Windows10-APICodePack-ExtendedLinguisticServices](https://www.nuget.org/packages/Microsoft-Windows10-APICodePack-ExtendedLinguisticServices) | Dil tanıma, yazı sistemi tanıma ve harf çevirisi (transliteration) | <img src="https://badgen.net/nuget/v/Microsoft-Windows10-APICodePack-ExtendedLinguisticServices?label=&color=004880" alt=""> | <img src="https://badgen.net/nuget/dt/Microsoft-Windows10-APICodePack-ExtendedLinguisticServices?label=&color=004880" alt=""> |

Shell, ShellExtensions, Sensors ve ExtendedLinguisticServices, Core paketini kendisi ekler.

### Kurulum

#### .NET CLI
```
dotnet add package Microsoft-Windows10-APICodePack-Shell
```

#### NuGet Package Manager
```
Install-Package Microsoft-Windows10-APICodePack-Shell
```

Projen Windows hedeflemeli: `net8.0-windows`, `net10.0-windows` ya da .NET Framework 4.6.2 ve sonrası.

### Kullanım

#### Klasör seç
```csharp
using Microsoft.WindowsAPICodePack.Dialogs;

var dialog = new CommonOpenFileDialog { IsFolderPicker = true, Title = "Bir klasör seç" };
if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
{
    Console.WriteLine(dialog.FileName);
}
```

#### Task dialog ile soru sor
```csharp
using Microsoft.WindowsAPICodePack.Dialogs;

using (var dialog = new TaskDialog())
{
    dialog.Caption = "Uygulamam";
    dialog.InstructionText = "Yeni sürüm hazır";
    dialog.Text = "Şimdi kurulsun mu?";
    dialog.StandardButtons = TaskDialogStandardButtons.Yes | TaskDialogStandardButtons.No;
    if (dialog.Show() == TaskDialogResult.Yes)
    {
        // kur
    }
}
```

#### Görev çubuğu düğmesinde ilerleme göster
```csharp
using Microsoft.WindowsAPICodePack.Taskbar;

TaskbarManager.Instance.SetProgressState(TaskbarProgressBarState.Normal);
TaskbarManager.Instance.SetProgressValue(40, 100);
```

#### Dosya özelliklerini ve bilinen klasörleri oku
```csharp
using Microsoft.WindowsAPICodePack.Shell;

string downloads = KnownFolders.Downloads.Path;

var photo = ShellFile.FromFilePath(@"C:\Fotograflar\tatil.jpg");
string camera = photo.Properties.System.Photo.CameraModel.Value;
uint? width = photo.Properties.System.Image.HorizontalSize.Value;
```

#### Pil durumuna bak
```csharp
using Microsoft.WindowsAPICodePack.ApplicationServices;

if (PowerManager.IsBatteryPresent)
{
    Console.WriteLine($"Pil: %{PowerManager.BatteryLifePercent}");
}
```

**[Wiki](https://github.com/doxa-labs/Windows-API-Code-Pack-1.1/wiki)** her alan için bir rehber içerir: task dialog, dosya seçiciler, görev çubuğu, shell özellikleri, güç ve ağ, sensörler, dil servisleri ve shell eklentileri. Wiki İngilizcedir.

[Samples](source/Samples) klasöründe her alan için bir demo var: Explorer browser, jump list, thumbnail toolbar, sensörler, shell özellikleri ve fazlası.

### Platform desteği

| Projenin hedefi | Paketin kullandığı |
| :-- | :-- |
| .NET 10 ve sonrası (`net10.0-windows`) | `net10.0-windows` |
| .NET 8 ve .NET 9 (`net8.0-windows`, `net9.0-windows`) | `net8.0-windows` |
| .NET Framework 4.8 ve 4.8.1 | `net48` |
| .NET Framework 4.7.2 | `net472` |
| .NET Framework 4.6.2 - 4.7.1 | `net462` |

Paketler Windows API'lerini çağırır. Bu yüzden yalnız Windows'ta çalışır. Windows 11 üzerinde .NET 10 ve .NET Framework 4.8 ile test edildi.

### 1.x sürümünden geçiş

- 2.0.0'da namespace, tip ve üyeler 1.1.8 ile aynıdır. Sürüm numarasını güncelle ve projeyi yeniden derle.
- .NET Core 3.1, .NET 5, .NET 6 ve .NET 7 hedefleri kalktı, çünkü Microsoft bu sürümlerin desteğini bitirdi. .NET 8'e geçemiyorsan 1.1.8'de kal.
- Assembly'ler 2.0.0.0 sürümüyle strong-name imzalıdır. SDK tipi .NET Framework projeleri binding redirect'leri kendisi oluşturur.
- `Microsoft-WindowsAPICodePack-*` paketlerinden ("Windows10" olmayanlar) mi geliyorsun? Namespace'ler aynıdır. Önce o paketleri kaldır. Böylece aynı assembly'nin iki kopyası çakışmaz.

### Neden bu fork

Microsoft, Windows API Code Pack üzerinde 2010'da çalışmayı bıraktı. [Aybe](https://github.com/aybe/Windows-API-Code-Pack-1.1) kaynağı GitHub'a koydu. [contre](https://github.com/contre/Windows-API-Code-Pack-1.1) açık düzeltmeleri topladı ve .NET Core sürümlerini yayınladı. [doxa-labs](https://github.com/doxa-labs) bakımındaki bu fork, contre'nin son düzeltmelerini alır ve .NET 8 ile .NET 10 desteği ekler.

Bu projenin Microsoft ile bir bağı yoktur ve Microsoft onaylı değildir. Microsoft ve Windows, Microsoft şirketler grubunun ticari markalarıdır.

### Sürüm notları

#### v2.0.0 - Aralık 2026
- Yeni hedefler: `net10.0-windows`, `net8.0-windows`, `net462`. Kalkanlar: `netcoreapp3.1`, `net5.0-windows`, `net6.0-windows`, `net47` (`net462`, .NET Framework 4.7'yi de kapsar).
- contre'den alınan düzeltmeler: `TaskDialog.DefaultButton` yok sayılıyordu. `CommonFileDialogFilter`, `".txt"` içindeki noktayı silmiyordu.
- `ExplorerBrowser.PropertyBagName`, .NET 10 WinForms designer analyzer'ından (WFO1000) geçer.
- Yeni logo, her paket için ayrı açıklama, .NET SDK'dan gelen Source Link, her paketin içinde orijinal lisans dosyası.
- Sürümleri GitHub Actions, NuGet Trusted Publishing ile yayınlar.

Eski sürümler için [CHANGELOG](CHANGELOG.md) dosyasına bak.

### Hata bildirimi

Issue açarken şunları yaz:

- ne yaptığını, kısa bir kod örneğiyle
- ne beklediğini
- bunun yerine ne olduğunu, varsa exception metniyle
- .NET ve Windows sürümünü

### Lisans

Kod, orijinal [Microsoft Windows API Code Pack lisansı](LICENSE) ile yayınlanır ([Web Archive](http://web.archive.org/web/20130717101016/http://archive.msdn.microsoft.com/WindowsAPICodePack/Project/License.aspx) üzerinden alındı). Lisans, kodu Windows'ta çalışan programlarda kullanmana, değiştirmene ve dağıtmana izin verir.

### Destek ve iletişim

https://github.com/doxa-labs/Windows-API-Code-Pack-1.1 ya da http://doxalabs.co.uk adresini ziyaret et.
