# DISKVISION 1.0.0 — Test Raporu

Tarih: 27 Kasım 2026 · Kaynak: GitHub Actions çalıştırması [#45967660180](https://github.com/furkantr1923/DISKVISION/actions/runs/45967660180) ve yerel Linux derleme ortamı.

Bu rapordaki her “geçti” sonucu, testler **gerçekten çalıştırılarak** elde edilmiştir.

## 1. Özet

| Test grubu | Ortam | Toplam | Geçti | Başarısız | Çalıştırılamadı |
|---|---|---:|---:|---:|---:|
| Birim testleri (`DISKVISION.UnitTests`) | Windows Server 2025 (CI) + Linux | 103 | 103 | 0 | 0 |
| Entegrasyon testleri (`DISKVISION.IntegrationTests`) | Windows Server 2025 (CI) + Linux (root olmayan kullanıcı) | 28 | 28 | 0 | 0 |
| Windows platform testleri (`DISKVISION.WindowsTests`) | Windows Server 2025 (CI) | 10 | 10 | 0 | 0 |
| Uygulama başlangıç testi (`--smoke-test`) | Windows Server 2025 (CI) | 5 ekran | 5 | 0 | 0 |
| Kurulum testi (sessiz kur → kurulu uygulamayı aç → kaldır) | Windows Server 2025 (CI) | 1 | 1 | 0 | 0 |
| Derleme | Linux + Windows | — | 0 hata, 0 uyarı | — | — |

CI ortamı: `windows-latest` → Microsoft Windows Server 2025 Datacenter, derleme 26100, .NET SDK 10.0.x. Diskler: 2 × “Msft Virtual Disk” (SAS, 150 GB).

## 2. İstenen test kapsamı ve karşılığı

| Gereksinim | Test(ler) | Sonuç |
|---|---|---|
| Uygulama başlangıcı | `--smoke-test` (yayınlanmış EXE ve kurulu EXE) | ✅ Geçti |
| Disk algılama | `Cim_provider_reads_real_disks_partitions_and_volumes`, `Builds_internal_disks_…_excludes_usb` | ✅ Geçti |
| HDD/SSD sınıflandırma | `Classifies_hdd_and_ssd` (6 durum), `Only_internal_buses_are_supported` (9 durum) | ✅ Geçti |
| Bölüm bilgisi | `Partition_types_are_named`, `Partition_style_display`, CIM testi (NTFS + DriveInfo çapraz doğrulama) | ✅ Geçti |
| Kapasite hesapları | `CapacityCalculatorTests` (6), `Inconsistent_volume_values_never_produce_negative_used` | ✅ Geçti |
| Boş alan hesapları | `Free_larger_than_total…`, `Negative_free_is_clamped`, `Summary_totals_and_pie_data_are_consistent` | ✅ Geçti |
| Pasta grafik verisi | `Summary_totals_and_pie_data_are_consistent`, `Dashboard_shows_real_inventory_and_pie_data` | ✅ Geçti |
| Sağlık bilgisi yok durumu | `Missing_health_shows_exact_unsupported_message`, `Unknown_status_code_is_not_invented`, `Zero_or_invalid_wear_is_not_displayed` | ✅ Geçti |
| Sıcaklık yok durumu | `Unavailable_temperature_shows_exact_message` (4 durum); CI'da gerçek sanal disk 0 °C bildirdi → “Sıcaklık bilgisi alınamıyor.” | ✅ Geçti |
| Performans verisi yok durumu | `Missing_counters_show_message_and_no_fabricated_values`, `Performance_counters_initialize_and_sample_without_fabrication` | ✅ Geçti |
| Okuma testi iptali | `Cancellation_stops_test_and_cleans_up` | ✅ Geçti |
| Depolama taraması iptali | `Scan_can_be_cancelled`, `Pre_cancelled_token_does_not_scan` | ✅ Geçti |
| İzin reddedilen klasörler | `Permission_denied_folders_are_skipped_without_crash`, `Inaccessible_root_reports_access_error` (Linux: chmod 000, Windows: Deny ACL) | ✅ Geçti |
| Sembolik bağlantılar | `Symbolic_link_loops_are_not_followed`, `Symlink_inside_cleanup_root_never_reaches_target_files` | ✅ Geçti |
| Temizlik önizleme | `Preview_lists_files_without_deleting_anything`, `Cleanup_preview_on_real_system_does_not_delete_anything` | ✅ Geçti |
| Temizlik onayı | `Cleanup_requires_explicit_confirmation`, `Nothing_selected_means_nothing_cleaned` | ✅ Geçti |
| Temizlik iptali | `Cleanup_can_be_cancelled_and_reports_partial_result` | ✅ Geçti |
| Korunan klasör hariç tutma | `Protected_folders_are_excluded_even_if_misconfigured_as_root`, `Browser_credential_files_…_never_listed`, `All_cleanup_roots_pass_the_safety_guard…`, `PathGuardTests` (9) | ✅ Geçti |
| Eksik diskler | `Disk_removed_between_refreshes_is_handled`, `Provider_failure_returns_turkish_error…`, `Speed_test_rejects_missing_drive` | ✅ Geçti |
| Geçersiz yollar | `Invalid_scan_targets_are_rejected` (6), `Invalid_or_missing_paths_are_rejected`, `Path_traversal_outside_root_is_blocked`, `Elevated_host_rejects_unsafe_result_paths…` | ✅ Geçti |
| Windows 10/11 uyumluluğu | Bkz. bölüm 4 | ⚠️ Kısmen |

## 3. CI'da gerçek donanımdan ölçülen değerler

- Disk envanteri: 2 disk, toplam 300 GB, kullanılan 124 GB, boş 176 GB; sistem diski %80,8 dolu → “Orta”.
- Sağlık: Windows `HealthStatus = 0` → “Sağlıklı”. Sıcaklık ve aşınma sayaçları 0 döndü → değer gösterilmedi.
- Performans sayaçları: Kullanım %0,2 · gecikme 1,63 ms · IOPS 1 (ilk örnek bilinçli olarak gösterilmez).
- Okuma hız testi (64 MB, önbellek atlandı): 220 MB/sn ve önceki bir çalıştırmada 1058 MB/sn. Değerin bulut sanal diskinde değişken olması beklenen bir durumdur. Test dosyası her seferinde silindi.
- Depolama analizi: `C:\Program Files\dotnet` → 12,6 GB, 77.920 dosya, 11.302 klasör, 41 sn.
- Temizlik önizlemesi: 10 kategori listelendi. Hiçbir dosya silinmedi; önizleme testi dosyanın yerinde kaldığını doğruladı.
- Kurulum: `%LOCALAPPDATA%\Programs\DISKVISION` dizinine kuruldu. Başlat menüsü kısayolu ve kaldırma kaydı oluştu; başlangıç kaydı ve hizmet eklenmedi. Kurulu uygulama açıldı. Kaldırma sonrasında EXE, kısayol ve kayıt anahtarı silindi.

## 4. Çalıştırılamayan testler ve platform sınırlamaları

| Konu | Durum |
|---|---|
| Windows 10 ve Windows 11 **masaüstü** sürümlerinde elle test | Çalıştırılamadı: geliştirme ortamında masaüstü Windows yok. CI, aynı NT çekirdeğini ve aynı Storage/CIM API'lerini kullanan Windows Server 2025 (26100) üzerinde çalışır. Windows 11 24H2 de 26100 derlemesidir. |
| Fiziksel HDD/SSD/NVMe üzerinde sıcaklık ve aşınma | Çalıştırılamadı: CI diskleri sanal ve sayaç sağlamıyor. Yorumlama mantığı birim testleriyle doğrulandı. |
| UAC yükseltme penceresi (etkileşimli) | Çalıştırılamadı: CI etkileşimsizdir. Yükseltilmiş görev sunucusu (`ElevatedTaskHost`) doğrudan test edildi. |
| Gerçek dosya silme ile temizlik (Windows) | Bilinçli olarak CI'da yapılmadı. Silme davranışı izole geçici klasörlerde entegrasyon testleriyle doğrulandı. |
| Kurulumda .NET çalışma zamanı eksik senaryosu | Çalıştırılamadı: CI'da çalışma zamanı kurulu. Sessiz modda uyarı engellemeyecek şekilde (`/SD IDNO`) yapılandırıldı. |
| Yüksek DPI / çoklu monitör | Elle doğrulanmadı. Uygulama PerMonitorV2 DPI farkındalığıyla derlenir. |
| Bilinen arayüz notu | 1024 piksel genişliğindeki ekranlarda Diskler sayfasındaki bölüm tablosu yatay kaydırma çubuğu gösterir. |

## 5. Testleri yeniden çalıştırma

```powershell
dotnet test tests/DISKVISION.UnitTests -c Release
dotnet test tests/DISKVISION.IntegrationTests -c Release
dotnet test tests/DISKVISION.WindowsTests -c Release
build\publish\DISKVISION.exe --smoke-test C:\temp\smoke.txt
```
