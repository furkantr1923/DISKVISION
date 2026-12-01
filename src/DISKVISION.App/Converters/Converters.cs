using System.Globalization;
using System.Windows;
using System.Windows.Data;
using DiskVision.App.Controls;
using DiskVision.Core.Models;

namespace DiskVision.App.Converters;

/// <summary>Doluluk/sağlık/sıcaklık durumunu tutarlı durum rengine çevirir.</summary>
public sealed class StatusBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value switch
    {
        UsageLevel l => Palette.Get(l.ToString()),
        HealthState.Healthy => Palette.Get("Normal"),
        HealthState.Warning => Palette.Get("Medium"),
        HealthState.Unhealthy => Palette.Get("Critical"),
        TemperatureState.Normal => Palette.Get("Normal"),
        TemperatureState.High => Palette.Get("Critical"),
        string key => Palette.Get(key),
        _ => Palette.Get("Other"),
    };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var flag = value is true;
        return flag ^ Invert ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}

public sealed class NullToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var hasValue = value is not null && (value is not string s || s.Length > 0);
        return hasValue ^ Invert ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}

public sealed class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;
}
