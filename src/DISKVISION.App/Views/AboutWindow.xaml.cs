using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;

namespace DiskVision.App.Views;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        VersionText.Text = $"Sürüm {version?.ToString(3)} · {RuntimeInformation.FrameworkDescription}";
    }
}
