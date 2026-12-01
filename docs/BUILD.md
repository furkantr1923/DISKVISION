# Derleme Talimatları

## Gereksinimler

| Araç | Sürüm | Not |
|---|---|---|
| .NET SDK | 10.0.100 veya üzeri | `global.json` en son 10.0 özellik bandına ileri sarar |
| NSIS | 3.x | Yalnızca `Setup.exe` üretmek için (`makensis`) |
| İşletim sistemi | Windows 10/11 (çalıştırma ve Windows testleri için) | Derleme Linux/macOS üzerinde de yapılabilir (`EnableWindowsTargeting`) |

## Adımlar

```powershell
# 1) Derle (0 uyarı / 0 hata hedeflenir)
dotnet build DISKVISION.sln -c Release

# 2) Testler
dotnet test tests/DISKVISION.UnitTests        -c Release
dotnet test tests/DISKVISION.IntegrationTests -c Release   # izin reddi testi yönetici OLMAYAN kullanıcıyla anlamlıdır (Linux'ta root olmayan)
dotnet test tests/DISKVISION.WindowsTests     -c Release   # yalnızca Windows

# 3) Portable tek dosya EXE (framework-dependent, ~2 MB)
dotnet publish src/DISKVISION.App/DISKVISION.App.csproj -c Release -r win-x64 --self-contained false `
  -p:PublishSingleFile=true -p:DebugType=none -o build/publish

# 4) Kurulum sihirbazı -> build/DISKVISION-Setup-1.0.0.exe
cd installer
makensis -DVERSION=1.0.0 DISKVISION.nsi

# 5) Başlangıç testi (isteğe bağlı): tüm ekranları açar, sonuçları ve ekran görüntülerini yazar
build\publish\DISKVISION.exe --smoke-test C:\temp\smoke.txt
```

## Self-contained alternatif

.NET çalışma zamanı kurulu olmayan bilgisayarlar için (yaklaşık 70 MB):

```powershell
dotnet publish src/DISKVISION.App/DISKVISION.App.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o build/publish-sc
```

## Sürekli entegrasyon

`.github/workflows/build.yml` her `main` gönderiminde `windows-latest` üzerinde derler, üç test projesini çalıştırır, uygulamayı yayınlar, `--smoke-test` ile gerçek arayüzü açıp ekran görüntüsü alır ve sonuçları yapıt (artifact) olarak yükler.

## Komut satırı bağımsız değişkenleri

| Bağımsız değişken | Amaç |
|---|---|
| *(yok)* | Normal başlatma |
| `--smoke-test <dosya>` | Otomatik başlangıç testi; her ekranı yükler, sonucu ve ekran görüntülerini yazar, çıkar |
| `--elevated <görev> --result <dosya> [kategoriler]` | Yalnızca uygulamanın kendi UAC akışı tarafından kullanılır (`reliability`, `cleanup`, `cleanup-preview`) |
