using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace DarkControlPanel
{
    // Every colour of the dark theme lives here, so the look is easy to change.
    public static class Theme
    {
        public static Color Background { get; private set; } = Color.FromArgb(18, 18, 22);
        public static Color Card { get; private set; } = Color.FromArgb(30, 30, 38);
        public static Color Border { get; private set; } = Color.FromArgb(56, 56, 68);
        public static Color Text { get; private set; } = Color.FromArgb(232, 232, 240);
        public static Color TextMuted { get; private set; } = Color.FromArgb(150, 150, 168);
        public static Color Accent { get; private set; } = Color.FromArgb(0, 200, 170);
        public static Color TrackOff { get; private set; } = Color.FromArgb(70, 70, 84);

        public static void ApplyPreset(string preset)
        {
            switch (preset)
            {
                case "Midnight":
                    Background = Color.FromArgb(10, 16, 32);
                    Card = Color.FromArgb(18, 29, 52);
                    Border = Color.FromArgb(44, 65, 100);
                    Text = Color.FromArgb(238, 242, 250);
                    TextMuted = Color.FromArgb(146, 160, 184);
                    Accent = Color.FromArgb(79, 156, 255);
                    TrackOff = Color.FromArgb(59, 72, 96);
                    break;
                case "Forest":
                    Background = Color.FromArgb(13, 24, 20);
                    Card = Color.FromArgb(24, 39, 33);
                    Border = Color.FromArgb(53, 78, 67);
                    Text = Color.FromArgb(234, 244, 238);
                    TextMuted = Color.FromArgb(154, 178, 166);
                    Accent = Color.FromArgb(91, 205, 140);
                    TrackOff = Color.FromArgb(69, 91, 81);
                    break;
                case "Light":
                    Background = Color.FromArgb(238, 241, 245);
                    Card = Color.FromArgb(255, 255, 255);
                    Border = Color.FromArgb(200, 206, 215);
                    Text = Color.FromArgb(38, 43, 52);
                    TextMuted = Color.FromArgb(105, 112, 125);
                    Accent = Color.FromArgb(0, 145, 210);
                    TrackOff = Color.FromArgb(174, 181, 190);
                    break;
                default:
                    Background = Color.FromArgb(18, 18, 22);
                    Card = Color.FromArgb(30, 30, 38);
                    Border = Color.FromArgb(56, 56, 68);
                    Text = Color.FromArgb(232, 232, 240);
                    TextMuted = Color.FromArgb(150, 150, 168);
                    Accent = Color.FromArgb(0, 200, 170);
                    TrackOff = Color.FromArgb(70, 70, 84);
                    break;
            }
        }

        // Mixes two colours. t = 0 gives colour a, t = 1 gives colour b.
        public static Color Blend(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        // A rectangle with fully rounded ends (used by the toggle switch).
        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
