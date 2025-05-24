using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using WpfColor = System.Windows.Media.Color;

namespace DevPulseBuddy.App;

public static class ThemeManager
{
    public static bool IsDark { get; private set; }

    public static void Apply()
    {
        IsDark = DetectDarkMode();
        var r = Application.Current.Resources;

        if (IsDark)
        {
            r["AppBackground"] = Brush("#1C1C1C");
            r["AppSurface"]    = Brush("#252525");
            r["AppSurface2"]   = Brush("#2E2E2E");
            r["SubtleBrush"]   = Brush("#2E2E2E");
            r["AppForeground"] = Brush("#F2F2F2");
            r["AppMuted"]      = Brush("#9A9A9A");
            r["AppBorder"]     = Brush("#3A3A3A");
            r["AccentBrush"]   = Brush("#0078D4");
            r["AccentHover"]   = Brush("#1A8FE3");
            r["DangerBrush"]   = Brush("#C42B1C");
            r["SuccessBrush"]  = Brush("#107C10");
        }
        else
        {
            r["AppBackground"] = Brush("#F3F3F3");
            r["AppSurface"]    = Brush("#FFFFFF");
            r["AppSurface2"]   = Brush("#EBEBEB");
            r["SubtleBrush"]   = Brush("#EBEBEB");
            r["AppForeground"] = Brush("#1C1C1C");
            r["AppMuted"]      = Brush("#616161");
            r["AppBorder"]     = Brush("#D0D0D0");
            r["AccentBrush"]   = Brush("#0078D4");
            r["AccentHover"]   = Brush("#005A9E");
            r["DangerBrush"]   = Brush("#C42B1C");
            r["SuccessBrush"]  = Brush("#107C10");
        }

        r["AppIconSource"] = BuildWpfIcon();
    }

    public static System.Drawing.Icon BuildTrayIcon()
    {
        int sz = 32;
        using var bmp = new System.Drawing.Bitmap(sz, sz, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        using var g = System.Drawing.Graphics.FromImage(bmp);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

        using var bg = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0, 120, 212));
        g.FillRectangle(bg, 0, 0, sz, sz);

        using var font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        using var fg = new System.Drawing.SolidBrush(System.Drawing.Color.White);
        var sf = new System.Drawing.StringFormat
        {
            Alignment = System.Drawing.StringAlignment.Center,
            LineAlignment = System.Drawing.StringAlignment.Center
        };
        g.DrawString("DP", font, fg, new System.Drawing.RectangleF(0, 0, sz, sz), sf);

        return System.Drawing.Icon.FromHandle(bmp.GetHicon());
    }

    private static ImageSource BuildWpfIcon()
    {
        using var icon = BuildTrayIcon();
        var source = Imaging.CreateBitmapSourceFromHIcon(
            icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
        source.Freeze();
        return source;
    }

    private static SolidColorBrush Brush(string hex)
    {
        var color = (WpfColor)ColorConverter.ConvertFromString(hex);
        return new SolidColorBrush(color);
    }

    private static bool DetectDarkMode()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int i && i == 0;
        }
        catch { return true; }
    }
}
