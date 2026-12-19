using System.Threading;
using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class RenderHelpers
{
    public static readonly SKColor Bg = SKColor.Parse("#0F172A");
    public static readonly SKColor PanelBg = SKColor.Parse("#1E293B");
    public static readonly SKColor PanelBorder = SKColor.Parse("#334155");
    public static readonly SKColor TextPrimary = SKColor.Parse("#F8FAFC");
    public static readonly SKColor TextMuted = SKColor.Parse("#94A3B8");
    public static readonly SKColor Cyan = SKColor.Parse("#38BDF8");
    public static readonly SKColor Amber = SKColor.Parse("#F59E0B");
    public static readonly SKColor Emerald = SKColor.Parse("#10B981");
    public static readonly SKColor Rose = SKColor.Parse("#F43F5E");
    public static readonly SKColor Violet = SKColor.Parse("#A78BFA");
    public static readonly SKColor Teal = SKColor.Parse("#2DD4BF");
    public static readonly SKColor Slate = SKColor.Parse("#64748B");
    public static readonly SKColor NodeDefault = SKColor.Parse("#334155");

    private static readonly ThreadLocal<(SKTypeface Regular, SKTypeface Bold)> SharedFonts = new(LoadFonts);

    public static (SKTypeface Regular, SKTypeface Bold) GetSharedFonts() => SharedFonts.Value;

    public static (SKTypeface Regular, SKTypeface Bold) LoadFonts()
    {
        var regular = SKTypeface.FromFamilyName("Helvetica", SKFontStyle.Normal) ?? SKTypeface.Default;
        var bold = SKTypeface.FromFamilyName("Helvetica", SKFontStyle.Bold) ?? SKTypeface.Default;
        return (regular, bold);
    }

    public static void DrawHeader(
        SKCanvas canvas,
        int width,
        string title,
        string detail,
        SKTypeface boldTypeface,
        SKTypeface regularTypeface)
    {
        using var headerPaint = new SKPaint { Color = PanelBg, IsAntialias = true };
        canvas.DrawRect(0, 0, width, 74, headerPaint);

        using var linePaint = new SKPaint { Color = PanelBorder, StrokeWidth = 1.5f };
        canvas.DrawLine(0, 74, width, 74, linePaint);

        using var titleFont = new SKFont(boldTypeface, 20f);
        using var detailFont = new SKFont(regularTypeface, 14.5f);
        using var textPaint = new SKPaint { Color = TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = TextMuted, IsAntialias = true };

        canvas.DrawText(title, 24, 30, SKTextAlign.Left, titleFont, textPaint);
        canvas.DrawText(detail, 24, 56, SKTextAlign.Left, detailFont, mutedPaint);
    }

    public static void DrawRoundedPanel(SKCanvas canvas, SKRect rect, float radius)
    {
        using var rr = new SKRoundRect(rect, radius);
        using var fillPaint = new SKPaint { Color = PanelBg, IsAntialias = true, Style = SKPaintStyle.Fill };
        using var strokePaint = new SKPaint { Color = PanelBorder, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f };
        canvas.DrawRoundRect(rr, fillPaint);
        canvas.DrawRoundRect(rr, strokePaint);
    }

    public static void DrawLegend(
        SKCanvas canvas,
        SKTypeface regularTypeface,
        (SKColor Color, string Label)[] items)
    {
        using var font = new SKFont(regularTypeface, 12.5f);
        using var textPaint = new SKPaint { Color = TextMuted, IsAntialias = true };

        float x = 24;
        float y = 472;
        foreach (var (color, label) in items)
        {
            using var dotPaint = new SKPaint { Color = color, IsAntialias = true };
            canvas.DrawCircle(x + 6, y - 4, 6, dotPaint);
            canvas.DrawText(label, x + 18, y, SKTextAlign.Left, font, textPaint);
            x += 172;
        }
    }
}
