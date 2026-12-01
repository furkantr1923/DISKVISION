using System.Windows;
using System.Windows.Media;
using DiskVision.App.Controls;

namespace DiskVision.App.Views;

public enum DialogKind
{
    Info,
    Question,
    Error,
}

/// <summary>Sistem dilinden bağımsız, tamamen Türkçe iletişim kutusu.</summary>
public partial class DialogWindow : Window
{
    public DialogWindow()
    {
        InitializeComponent();
    }

    public static bool Show(Window? owner, string title, string message, DialogKind kind, string confirmText, string? cancelText)
    {
        var dialog = new DialogWindow { Title = title };
        dialog.TitleText.Text = title;
        dialog.MessageText.Text = message;
        dialog.ConfirmButton.Content = confirmText;
        if (cancelText is null)
        {
            dialog.CancelButton.Visibility = Visibility.Collapsed;
            dialog.ConfirmButton.IsCancel = true;
        }
        else
        {
            dialog.CancelButton.Content = cancelText;
        }

        (dialog.IconText.Text, dialog.IconText.Foreground) = kind switch
        {
            DialogKind.Error => ("", Palette.Get("Critical")),
            DialogKind.Question => ("", Palette.Get("Medium")),
            _ => ("", (Brush)Palette.Get("Used")),
        };

        if (owner is not null)
        {
            dialog.Owner = owner;
        }
        else
        {
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        return dialog.ShowDialog() == true;
    }

    private void OnConfirm(object sender, RoutedEventArgs e) => DialogResult = true;

    private void OnCancel(object sender, RoutedEventArgs e) => DialogResult = false;
}
