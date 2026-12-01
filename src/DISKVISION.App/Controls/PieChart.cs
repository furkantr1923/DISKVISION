using System.Collections;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Media;
using DiskVision.Presentation.ViewModels;

namespace DiskVision.App.Controls;

/// <summary>Hafif, bağımlılıksız halka (donut) grafik. Dilimler <see cref="PieSliceItem"/> listesinden çizilir.</summary>
public sealed class PieChart : FrameworkElement
{
    public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
        nameof(ItemsSource), typeof(IEnumerable), typeof(PieChart),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnItemsSourceChanged));

    public static readonly DependencyProperty InnerRadiusRatioProperty = DependencyProperty.Register(
        nameof(InnerRadiusRatio), typeof(double), typeof(PieChart),
        new FrameworkPropertyMetadata(0.62, FrameworkPropertyMetadataOptions.AffectsRender));

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public double InnerRadiusRatio
    {
        get => (double)GetValue(InnerRadiusRatioProperty);
        set => SetValue(InnerRadiusRatioProperty, value);
    }

    private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var chart = (PieChart)d;
        if (e.OldValue is INotifyCollectionChanged oldCollection)
        {
            oldCollection.CollectionChanged -= chart.OnCollectionChanged;
        }

        if (e.NewValue is INotifyCollectionChanged newCollection)
        {
            newCollection.CollectionChanged += chart.OnCollectionChanged;
        }
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => InvalidateVisual();

    protected override void OnRender(DrawingContext drawingContext)
    {
        var size = Math.Min(ActualWidth, ActualHeight);
        if (size <= 2)
        {
            return;
        }

        var center = new Point(ActualWidth / 2, ActualHeight / 2);
        var outer = size / 2 - 1;
        var inner = outer * Math.Clamp(InnerRadiusRatio, 0, 0.95);
        var slices = ItemsSource?.OfType<PieSliceItem>().Where(s => s.Value > 0).ToList() ?? [];
        var total = slices.Sum(s => s.Value);

        if (total <= 0)
        {
            drawingContext.DrawGeometry(Palette.Get("Empty"), null, Ring(center, outer, inner, 0, 359.999));
            return;
        }

        var start = -90.0;
        foreach (var slice in slices)
        {
            var sweep = slice.Value / total * 360.0;
            if (sweep >= 359.999)
            {
                sweep = 359.999;
            }

            drawingContext.DrawGeometry(Palette.Get(slice.CategoryKey), null, Ring(center, outer, inner, start, sweep));
            start += sweep;
        }
    }

    private static StreamGeometry Ring(Point c, double outer, double inner, double startDeg, double sweepDeg)
    {
        var a0 = startDeg * Math.PI / 180;
        var a1 = (startDeg + sweepDeg) * Math.PI / 180;
        var large = sweepDeg > 180;

        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(new Point(c.X + outer * Math.Cos(a0), c.Y + outer * Math.Sin(a0)), true, true);
            ctx.ArcTo(new Point(c.X + outer * Math.Cos(a1), c.Y + outer * Math.Sin(a1)), new Size(outer, outer), 0, large, SweepDirection.Clockwise, true, false);
            if (inner > 0)
            {
                ctx.LineTo(new Point(c.X + inner * Math.Cos(a1), c.Y + inner * Math.Sin(a1)), true, false);
                ctx.ArcTo(new Point(c.X + inner * Math.Cos(a0), c.Y + inner * Math.Sin(a0)), new Size(inner, inner), 0, large, SweepDirection.Counterclockwise, true, false);
            }
            else
            {
                ctx.LineTo(c, true, false);
            }
        }

        geometry.Freeze();
        return geometry;
    }
}

/// <summary>Grafik ve durum renklerinin tek kaynağı.</summary>
public static class Palette
{
    private static readonly Dictionary<string, Brush> Brushes = new()
    {
        ["Used"] = Create("#0067C0"),
        ["Free"] = Create("#D9E8F5"),
        ["Other"] = Create("#9AA0A6"),
        ["Empty"] = Create("#E6E6E6"),
        ["Normal"] = Create("#0F7B0F"),
        ["Medium"] = Create("#C15A00"),
        ["Critical"] = Create("#C42B1C"),
        ["Palette0"] = Create("#0067C0"),
        ["Palette1"] = Create("#2D7D9A"),
        ["Palette2"] = Create("#8764B8"),
        ["Palette3"] = Create("#CA5010"),
        ["Palette4"] = Create("#0F7B0F"),
        ["Palette5"] = Create("#C239B3"),
        ["Palette6"] = Create("#986F0B"),
        ["Palette7"] = Create("#7A7574"),
    };

    public static Brush Get(string? key) =>
        key is not null && Brushes.TryGetValue(key, out var brush) ? brush : Brushes["Other"];

    private static SolidColorBrush Create(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }
}
