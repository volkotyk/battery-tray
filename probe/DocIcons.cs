using System.Drawing;
using System.Drawing.Imaging;
using BatteryTray;

/// <summary>
/// Writes the README images with the app's own IconPainter: one PNG per state and four charging frames.
/// IconPainter follows the current taskbar theme, so the background does too.
/// </summary>
internal static class DocIcons
{
    private const int Scale = 4, Px = 16 * Scale, Pad = 2 * Scale;
    private static readonly Color Taskbar = IsLightTaskbar() ? Color.FromArgb(243, 243, 243) : Color.FromArgb(32, 32, 32);

    private static bool IsLightTaskbar()
    {
        using var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        return k?.GetValue("SystemUsesLightTheme") is int v && v != 0;
    }

    public static void Write(string dir)
    {
        Directory.CreateDirectory(dir);
        Save(dir, "level", new BatteryState(72, false), headset: true);
        Save(dir, "low", new BatteryState(28, false), headset: false);
        Save(dir, "critical", new BatteryState(12, false), headset: true);
        Save(dir, "asleep", new BatteryState(null, false, Presence: Presence.Asleep), headset: false, last: 64);
        Save(dir, "off", new BatteryState(null, false, Presence: Presence.Off), headset: true);
        Save(dir, "missing", BatteryState.Missing(""), headset: false);
        for (int phase = 0; phase < 4; phase++)
            Save(dir, $"charging-{phase}", new BatteryState(45, true), headset: false, phase);
    }

    private static void Save(string dir, string name, BatteryState s, bool headset, int phase = 0, int? last = null)
    {
        Icon icon = IconPainter.Draw(s, headset, phase, last, Px);
        try
        {
            using Bitmap src = icon.ToBitmap();
            using var bmp = new Bitmap(Px + 2 * Pad, Px + 2 * Pad);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Taskbar);
                g.DrawImageUnscaled(src, Pad, Pad);
            }
            bmp.Save(Path.Combine(dir, name + ".png"), ImageFormat.Png);
        }
        finally { IconPainter.Destroy(icon); }
    }
}
