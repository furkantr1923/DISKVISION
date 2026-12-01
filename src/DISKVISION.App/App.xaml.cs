using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using DiskVision.App.Services;
using DiskVision.Core.Interfaces;
using DiskVision.Core.Services;
using DiskVision.Infrastructure.Cleanup;
using DiskVision.Infrastructure.Disk;
using DiskVision.Infrastructure.Elevation;
using DiskVision.Infrastructure.Logging;
using DiskVision.Infrastructure.Performance;
using DiskVision.Infrastructure.Shell;
using DiskVision.Infrastructure.Storage;
using DiskVision.Presentation.Mvvm;
using DiskVision.Presentation.Services;
using DiskVision.Presentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace DiskVision.App;

public partial class App : Application
{
    private ServiceProvider? _services;
    private IAppLogger _logger = NullLogger.Instance;

    protected override void OnStartup(StartupEventArgs e)
    {
        _logger = new FileLogger();

        // Yalnızca belirli bir görev için UAC ile yükseltilmiş başlatma: arayüz açılmaz.
        if (ElevatedTaskHost.IsElevatedInvocation(e.Args))
        {
            Shutdown(ElevatedTaskHost.Run(e.Args, _logger));
            return;
        }

        base.OnStartup(e);
        ApplyTurkishCulture();

        var dialogs = new WpfDialogService();
        DispatcherUnhandledException += (_, args) =>
        {
            _logger.Error("İşlenmeyen arayüz hatası.", args.Exception);
            dialogs.ShowError("Beklenmeyen hata", "İşlem tamamlanamadı. Uygulama çalışmaya devam ediyor; ayrıntılar yerel günlük dosyasına kaydedildi.");
            args.Handled = true;
        };
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            _logger.Error("Gözlemlenmeyen görev hatası.", args.Exception);
            args.SetObserved();
        };
        AsyncRelayCommand.UnhandledError = ex =>
        {
            _logger.Error("Komut hatası.", ex);
            dialogs.ShowError("Beklenmeyen hata", "İşlem tamamlanamadı. Ayrıntılar yerel günlük dosyasına kaydedildi.");
        };

        _services = ConfigureServices(dialogs);
        var main = _services.GetRequiredService<MainViewModel>();
        var window = new MainWindow { DataContext = main };
        MainWindow = window;

        var smokeIndex = Array.FindIndex(e.Args, a => a.Equals("--smoke-test", StringComparison.OrdinalIgnoreCase));
        if (smokeIndex >= 0)
        {
            var output = smokeIndex + 1 < e.Args.Length ? e.Args[smokeIndex + 1] : null;
            window.ContentRendered += async (_, _) => await RunSmokeTestAsync(main, output);
        }

        window.Show();
        main.SelectedPage = main.Pages[0];
        _logger.Info("DISKVISION başlatıldı.");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_services is not null && _services.GetService<MainViewModel>() is { } main)
        {
            main.SelectedPage?.OnNavigatedFrom();
        }

        _services?.Dispose();
        base.OnExit(e);
    }

    private ServiceProvider ConfigureServices(IDialogService dialogs)
    {
        var services = new ServiceCollection();
        services.AddSingleton(_logger);
        services.AddSingleton(dialogs);
        services.AddSingleton(TimeProvider.System);

        // Altyapı (Windows)
        services.AddSingleton<IDiskInfoProvider, CimDiskInfoProvider>();
        services.AddSingleton<IReliabilityProvider, CimReliabilityProvider>();
        services.AddSingleton<IElevatedReliabilityReader, ElevatedReliabilityReader>();
        services.AddSingleton<IPerformanceMonitorFactory, PdhPerformanceMonitorFactory>();
        services.AddSingleton<ICleanupLocationProvider, WindowsCleanupLocationProvider>();
        services.AddSingleton<IRecycleBinService, RecycleBinService>();
        services.AddSingleton<IProcessInspector, ProcessInspector>();
        services.AddSingleton<IElevatedCleanupRunner, ElevatedCleanupRunner>();
        services.AddSingleton<ISpeedTestLocationProvider, SpeedTestLocationProvider>();
        services.AddSingleton<IShellService, ShellService>();
        services.AddSingleton<IFolderPicker, WpfFolderPicker>();

        // Çekirdek servisler
        services.AddSingleton<IDiskInventoryService>(sp => new DiskInventoryService(
            sp.GetRequiredService<IDiskInfoProvider>(), sp.GetRequiredService<IReliabilityProvider>(), sp.GetRequiredService<IAppLogger>()));
        services.AddSingleton<IStorageScanner>(sp => new StorageScanner(sp.GetRequiredService<IAppLogger>()));
        services.AddSingleton<IReadSpeedTester>(sp => new ReadSpeedTester(sp.GetRequiredService<IAppLogger>()));
        services.AddSingleton(sp => new PathGuard(sp.GetRequiredService<ICleanupLocationProvider>().GetProtectedPaths()));
        services.AddSingleton<ICleanupEngine>(sp => new CleanupEngine(
            sp.GetRequiredService<PathGuard>(), sp.GetRequiredService<IRecycleBinService>(), sp.GetRequiredService<IProcessInspector>(),
            sp.GetRequiredService<TimeProvider>(), sp.GetRequiredService<IAppLogger>()));

        // Ekranlar
        services.AddSingleton<DashboardViewModel>();
        services.AddSingleton<DisksViewModel>();
        services.AddSingleton<StorageAnalysisViewModel>();
        services.AddSingleton<PerformanceViewModel>();
        services.AddSingleton<CleanupViewModel>();
        services.AddSingleton(sp => new MainViewModel(
        [
            sp.GetRequiredService<DashboardViewModel>(),
            sp.GetRequiredService<DisksViewModel>(),
            sp.GetRequiredService<StorageAnalysisViewModel>(),
            sp.GetRequiredService<PerformanceViewModel>(),
            sp.GetRequiredService<CleanupViewModel>(),
        ], dialogs));

        return services.BuildServiceProvider();
    }

    private static void ApplyTurkishCulture()
    {
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(culture.IetfLanguageTag)));
    }

    /// <summary>
    /// Otomatik başlangıç testi (CI): her ekranı sırayla açar, gerçek disk verisiyle yüklenmesini bekler ve sonucu dosyaya yazar.
    /// </summary>
    private async Task RunSmokeTestAsync(MainViewModel main, string? output)
    {
        var log = new List<string>();
        var exitCode = 0;
        try
        {
            var shotDir = output is null ? null : Path.Combine(Path.GetDirectoryName(Path.GetFullPath(output))!, "screens");
            if (shotDir is not null)
            {
                Directory.CreateDirectory(shotDir);
                MainWindow!.Width = 1280;
                MainWindow.Height = 820;
            }

            var index = 1;
            foreach (var page in main.Pages)
            {
                main.SelectedPage = page;
                if (main.LastNavigation is { } nav)
                {
                    await nav.WaitAsync(TimeSpan.FromSeconds(60));
                }

                switch (page)
                {
                    case StorageAnalysisViewModel analysis:
                        var dotnet = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet");
                        if (Directory.Exists(dotnet))
                        {
                            analysis.CustomFolder = dotnet;
                            await analysis.StartCommand.ExecuteAsync().WaitAsync(TimeSpan.FromMinutes(5));
                            log.Add($"    Analiz: {analysis.ResultSummary}");
                        }

                        break;
                    case PerformanceViewModel:
                        await Task.Delay(2500);
                        break;
                    case CleanupViewModel cleanup:
                        await cleanup.ScanAsync().WaitAsync(TimeSpan.FromMinutes(3)); // yalnızca önizleme; hiçbir şey silinmez
                        log.Add($"    Temizlik önizlemesi: {cleanup.Categories.Count} kategori");
                        break;
                }

                await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
                if (shotDir is not null)
                {
                    SaveScreenshot(Path.Combine(shotDir, $"{index:00}-{page.GetType().Name.Replace("ViewModel", string.Empty, StringComparison.Ordinal)}.png"));
                }

                index++;
                log.Add($"OK  {page.Title}");
            }

            var dashboard = main.Pages.OfType<DashboardViewModel>().Single();
            log.Add($"Disk sayısı: {dashboard.Disks.Count}; toplam: {dashboard.TotalText}; kullanılan: {dashboard.UsedText}; boş: {dashboard.FreeText}");
            foreach (var d in dashboard.Disks)
            {
                log.Add($"  Disk {d.Model.Number}: {d.Title} | {d.TypeDisplay} | {d.BusDisplay} | {d.CapacityText} | {d.PercentText} | bölüm: {d.Partitions.Count} | sağlık: {d.HealthText} | sıcaklık: {d.TemperatureStatus}");
            }

            if (dashboard.HasError)
            {
                log.Add("HATA: " + dashboard.ErrorMessage);
                exitCode = 2;
            }
        }
        catch (Exception ex)
        {
            log.Add("HATA: " + ex);
            exitCode = 1;
        }

        if (output is not null)
        {
            await File.WriteAllLinesAsync(output, log);
        }

        Shutdown(exitCode);
    }

    private void SaveScreenshot(string path)
    {
        if (MainWindow?.Content is not FrameworkElement root)
        {
            return;
        }

        root.UpdateLayout();
        var dpi = VisualTreeHelper.GetDpi(root);
        var bitmap = new RenderTargetBitmap(
            (int)(root.ActualWidth * dpi.DpiScaleX), (int)(root.ActualHeight * dpi.DpiScaleY), dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
        var background = new DrawingVisual();
        using (var dc = background.RenderOpen())
        {
            dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
        }

        bitmap.Render(background);
        bitmap.Render(root);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(path);
        encoder.Save(stream);
    }
}
