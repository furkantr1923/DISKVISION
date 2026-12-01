<p align="center">
  <img src="assets/diskvision.png" width="96" alt="DISKVISION simgesi" />
</p>

<h1 align="center">DISKVISION</h1>
<p align="center"><b>Disk Analysis &amp; Cleanup Utility</b><br/>Windows 10 / 11 için hafif, güvenli ve tamamen çevrimdışı disk analizi ve temizlik aracı</p>

<p align="center">
  <a href="https://github.com/furkantr1923/DISKVISION/actions/workflows/build.yml"><img src="https://github.com/furkantr1923/DISKVISION/actions/workflows/build.yml/badge.svg" alt="Derleme ve Test" /></a>
  <img src="https://img.shields.io/badge/.NET-10%20LTS-512BD4" alt=".NET 10" />
  <img src="https://img.shields.io/badge/WPF-MVVM-0067C0" alt="WPF MVVM" />
  <img src="https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6" alt="Windows 10/11" />
  <img src="https://img.shields.io/badge/Lisans-tüm%20hakları%20saklıdır-green" alt="MIT" />
</p>

---

## ✨ Özellikler

| Ekran | Ne yapar? |
|---|---|
| **Genel Bakış** | Toplam / kullanılan / boş kapasite, halka grafik, tüm dahili diskler, doluluk çubukları ve durum rozetleri (Normal · Orta · Kritik) |
| **Diskler** | Model, tür (HDD / SSD / NVMe SSD), bağlantı, bölüm stili, bölümler, sürücü harfleri, dosya sistemi; Windows'un bildirdiği sağlık durumu ve sıcaklık |
| **Depolama Analizi** | Seçilen disk veya klasörde en büyük dosyalar, en büyük klasörler, dosya türüne göre dağılım; ilerleme ve iptal |
| **Performans** | Okuma/yazma hızı, disk kullanımı, ortalama gecikme, IOPS (Windows performans sayaçları); yıkıcı olmayan okuma hız testi |
| **Temizlik** | Geçici dosyalar, Windows önbellekleri, tarayıcı önbellekleri, Geri Dönüşüm Kutusu — önizleme ➜ seçim ➜ onay ➜ sonuç özeti |

**Ürün ilkeleri:** Ücretsiz · reklamsız · hesap yok · internet gerekmez · telemetri yok · tarama geçmişi tutulmaz · arka planda çalışmaz · yönetici izni olmadan açılır.

## 🖼️ Ekran görüntüleri

Görüntüler, GitHub Actions'taki gerçek Windows sunucusunda uygulamanın kendi başlangıç testi (`--smoke-test`) tarafından gerçek verilerle alınmıştır.

| Genel Bakış | Diskler |
|---|---|
| ![Genel Bakış](docs/screenshots/01-Dashboard.png) | ![Diskler](docs/screenshots/02-Disks.png) |
| **Depolama Analizi** | **Temizlik** |
| ![Depolama Analizi](docs/screenshots/03-StorageAnalysis.png) | ![Temizlik](docs/screenshots/05-Cleanup.png) |

## 📦 İndirme ve kurulum

[Releases](https://github.com/furkantr1923/DISKVISION/releases) sayfasından:

- **`DISKVISION-Setup-1.0.0.exe`** — Kurulum sihirbazı (kullanıcı bazlı, yönetici izni istemez; Başlat menüsü kısayolu ve standart kaldırma desteği)
- **`DISKVISION-1.0.0-portable-win-x64.zip`** — Kurulumsuz tek dosya `DISKVISION.exe`

> **Gereksinim:** [.NET 10 Masaüstü Çalışma Zamanı (x64)](https://dotnet.microsoft.com/download/dotnet/10.0). Kurulum sihirbazı eksikse bunu yerel olarak tespit eder ve resmi indirme sayfasını önerir; portable sürümde Windows aynı uyarıyı kendisi gösterir.

## 🛡️ Güvenlik tasarımı

Temizlik modülü **izin listesi (allowlist)** ile çalışır: yalnızca açıkça tanımlanmış kök klasörlerin *içindeki* dosyalar aday olabilir.

- `PathGuard` her dosyayı hem önizlemede hem silme anında yeniden doğrular: tam nitelikli yol, onaylı kökün içinde olma (benzer önekli klasör hilesi ve `..` gezinmesi engellenir), korunan klasör altında olmama, korunan dosya adı taşımama.
- **Hiçbir koşulda dokunulmayanlar:** Masaüstü, Belgeler, İndirilenler, Resimler, Videolar, Müzik, OneDrive, Roaming AppData, Program Files, System32 / WinSxS / Installer / SoftwareDistribution, System Volume Information, geri yükleme noktaları, `Windows.old`; tarayıcılarda `Login Data`, `Bookmarks`, `Cookies`, `History`, `logins.json`, `key4.db`, `places.sqlite` vb.
- Sembolik bağlantı ve junction'lar **izlenmez**; kök klasör hiçbir zaman silinmez; salt okunur / sistem dosyaları değiştirilmez; kullanımdaki dosyalar atlanır; geçici dosyalarda son 24 saatte değişenler atlanır.
- Tarayıcı açıkken o tarayıcının önbelleği temizlenmez.
- Kayıt defteri temizliği yoktur. Bölüm/biçimlendirme işlemi yoktur — uygulama yalnızca bilgi gösterir.
- **Yönetici izni yalnızca gerektiğinde:** `Windows\Temp` temizliği veya sıcaklık sayaçları için uygulama kendini UAC ile `--elevated <görev>` olarak kısa süreliğine başlatır. Yükseltilmiş işleme dosya yolu değil yalnızca kategori kimliği gönderilir.
- Kabuk komutu çalıştırılmaz: Gezgin'de gösterme, Geri Dönüşüm Kutusu ve UAC için resmi Windows API'leri kullanılır.

## 🧭 Dürüstlük ilkesi

- Sağlık yüzdesi **uydurulmaz**. Windows `HealthStatus` niteliksel durumunu bildirirse o gösterilir; SSD aşınma değeri yalnızca Windows raporlarsa gösterilir. Bilgi yoksa: *“Disk sağlık bilgisi bu donanımda desteklenmiyor.”*
- Sıcaklık yalnızca `MSFT_StorageReliabilityCounter` bildirirse gösterilir; yoksa: *“Sıcaklık bilgisi alınamıyor.”*
- Performans sayaçları okunamazsa değerler “—” olarak gösterilir; tahmin yapılmaz.
- Okuma hız testi yaklaşık bir göstergedir; donanım sertifikasyonu yerine geçmez. Temizlik performans artışı vaat etmez.

## 🏗️ Mimari

```
DISKVISION.sln
├── src/
│   ├── DISKVISION.Core            (net10.0)          Modeller, arayüzler, iş kuralları — platformdan bağımsız
│   │     DiskInventoryService · StorageScanner · CleanupEngine · PathGuard · ReadSpeedTester
│   │     DiskClassifier · HealthInterpreter · TemperatureInterpreter · UsageThresholds
│   ├── DISKVISION.Presentation    (net10.0)          MVVM ViewModel'lar ve UI servis arayüzleri — WPF'ye bağımlı değil
│   ├── DISKVISION.Infrastructure  (net10.0-windows)  Windows uygulamaları
│   │     Disk/        CIM: MSFT_PhysicalDisk, MSFT_Disk, MSFT_Partition, MSFT_Volume, MSFT_StorageReliabilityCounter
│   │     Performance/ PhysicalDisk performans sayaçları
│   │     Cleanup/     Onaylı konumlar, SHQueryRecycleBin / SHEmptyRecycleBin
│   │     Elevation/   İşlem bazlı UAC yükseltme
│   │     Shell/       SHOpenFolderAndSelectItems · Storage/ hız testi konumu · Logging/ yerel günlük
│   └── DISKVISION.App             (net10.0-windows)  WPF görünümleri, tema, PieChart kontrolü, DI kompozisyonu
└── tests/
    ├── DISKVISION.UnitTests        Core + ViewModel testleri
    ├── DISKVISION.IntegrationTests Gerçek dosya sistemi: tarama, symlink döngüsü, izin reddi, temizlik, hız testi
    └── DISKVISION.WindowsTests     Gerçek Windows API'leri (CI'da windows-latest üzerinde)
```

**Neden ayrı bir Presentation projesi?** ViewModel'lar WPF'ye bağımlı olmadığında onay diyaloğu, iptal ve “değer yoksa uydurma” kuralları arayüz açılmadan birim testleriyle doğrulanabilir.

Diğer kararlar: Microsoft.Extensions.DependencyInjection ile bağımlılık enjeksiyonu; tüm uzun işlemler `async` + `CancellationToken`; grafikler için harici kütüphane yerine ~100 satırlık kendi `PieChart` kontrolü; veritabanı yok. Üçüncü taraf bağımlılıklar yalnızca Microsoft paketleridir (`System.Management`, `System.Diagnostics.PerformanceCounter`, `Microsoft.Extensions.DependencyInjection`).

## 🔨 Derleme

```powershell
dotnet build DISKVISION.sln -c Release
dotnet test  DISKVISION.sln -c Release
dotnet publish src/DISKVISION.App -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o build/publish
makensis installer/DISKVISION.nsi
```

Ayrıntılar: [docs/BUILD.md](docs/BUILD.md) · Test raporu: [docs/TEST_REPORT.md](docs/TEST_REPORT.md)

## ⚠️ Bilinen sınırlamalar

- Yalnızca dahili SATA / NVMe / SAS / ATA / RAID diskler listelenir; USB, SD kart, iSCSI ve sanal diskler (VHD) bilerek hariç tutulur. Her depolama denetleyicisi için destek garanti edilmez.
- Sıcaklık ve SSD aşınma değerleri sürücü ve donanıma bağlıdır; çoğu sistemde yönetici izni gerekir.
- Sabit bağlantılar (hard link, ör. WinSxS) depolama analizinde birden fazla sayılabilir; yalnızca bulutta duran OneDrive dosyaları boyuta eklenmez.
- `Windows\Temp` kategorisinin boyutu standart kullanıcıyla tam hesaplanamaz; temizlik sırasında yükseltilmiş işlem aynı kurallarla yeniden tarar.
- Yalnızca x64 derlemesi sunulur.

## 📄 Dokümanlar

- [Derleme talimatları](docs/BUILD.md)
- [Test raporu](docs/TEST_REPORT.md)
- [Proje açıklaması — “Nasıl yaptın?”](docs/NASIL_YAPTIM.txt)

## 👤 Geliştirici

**Furkan** — [@furkantr1923](https://github.com/furkantr1923)

Tüm hakları saklıdır (bkz. LICENSE).

---

## 🔒 Kaynak kod ve lisans

Bu depo projenin **vitrin sürümüdür**. Arayüz katmanı, belgeler, ekran görüntüleri ve proje iskeleti paylaşılmıştır;
uygulamanın **çekirdek kodu** (iş mantığı, servisler, veri katmanı, algoritmalar ve testler) kapalı kaynaktır ve bu depoda yer almaz.

**© 2026 Furkan Baykal — Tüm hakları saklıdır.** İzinsiz kopyalama, dağıtım ve kullanım yasaktır ([LICENSE](LICENSE)).
Kodun tamamına erişim, kullanım izni veya iş birliği için [GitHub profilim](https://github.com/furkantr1923) üzerinden iletişime geçebilirsiniz.
