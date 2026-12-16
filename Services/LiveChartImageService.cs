using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.SKCharts;
using SkiaSharp;

namespace AutoLog.Services;

/// <summary>
/// LiveCharts2 nema komponentu za Blazor Server (samo za WebAssembly), pa grafike crtamo
/// na serveru (SKCartesianChart / SKPieChart) i šaljemo kao PNG (data URI).
/// </summary>
public class LiveChartImageService
{
    private static readonly SKColor[] Palette =
    {
        new(25, 118, 210), new(56, 142, 60), new(251, 140, 0),
        new(142, 36, 170), new(229, 57, 53), new(0, 151, 167)
    };

    // Paint objekti se ne dele između grafika/osa, zato se prave iznova na svakom mestu.
    private static SolidColorPaint TextPaint() => new(new SKColor(70, 70, 70));
    private static SolidColorPaint GridPaint() => new(new SKColor(225, 225, 225), 1);

    private readonly StatsService _stats;

    public LiveChartImageService(StatsService stats)
    {
        _stats = stats;
    }

    /// <summary>Stubičasti grafik: troškovi i servisi po mesecima.</summary>
    public async Task<string> MonthlyColumnChartAsync(int width = 820, int height = 380)
    {
        var months = await _stats.GetMonthlyTotalsAsync(6);

        var chart = new SKCartesianChart
        {
            Width = width,
            Height = height,
            Background = SKColors.White,
            Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Troškovi",
                    Values = months.Select(m => (double)m.Expenses).ToArray(),
                    Fill = new SolidColorPaint(Palette[0])
                },
                new ColumnSeries<double>
                {
                    Name = "Servisi",
                    Values = months.Select(m => (double)m.Services).ToArray(),
                    Fill = new SolidColorPaint(Palette[2])
                }
            },
            XAxes = new[]
            {
                new Axis
                {
                    Labels = months.Select(m => m.Label).ToArray(),
                    LabelsPaint = TextPaint(),
                    TextSize = 13
                }
            },
            YAxes = new[]
            {
                new Axis
                {
                    MinLimit = 0,
                    Labeler = value => value.ToString("N0"),
                    LabelsPaint = TextPaint(),
                    SeparatorsPaint = GridPaint(),
                    TextSize = 13
                }
            },
            LegendPosition = LegendPosition.Bottom,
            LegendTextPaint = TextPaint(),
            LegendTextSize = 14
        };

        using var image = chart.GetImage();
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return "data:image/png;base64," + Convert.ToBase64String(data.ToArray());
    }

    /// <summary>Pita: troškovi po kategorijama. Vraća null ako nema troškova.</summary>
    public async Task<string?> CategoryPieChartAsync(int width = 520, int height = 380)
    {
        var totals = await _stats.GetCategoryTotalsAsync();
        if (totals.Count == 0)
        {
            return null;
        }

        var series = totals
            .Select((t, i) => (ISeries)new PieSeries<double>
            {
                Name = t.Category,
                Values = new[] { (double)t.Total },
                Fill = new SolidColorPaint(Palette[i % Palette.Length])
            })
            .ToArray();

        var chart = new SKPieChart
        {
            Width = width,
            Height = height,
            Background = SKColors.White,
            Series = series,
            LegendPosition = LegendPosition.Right,
            LegendTextPaint = TextPaint(),
            LegendTextSize = 14
        };

        using var image = chart.GetImage();
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return "data:image/png;base64," + Convert.ToBase64String(data.ToArray());
    }
}
