using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;

internal static class BrandLogo
{
    private static Image _img;
    private static bool _tried;

    public static Image Get()
    {
        if (_tried) return _img;
        _tried = true;
        try
        {
            using (Stream s = Assembly.GetExecutingAssembly()
                                      .GetManifestResourceStream("express-logo.png"))
                if (s != null) using (Image t = Image.FromStream(s)) _img = new Bitmap(t);
        }
        catch { }
        return _img;
    }

    public static void Draw(Graphics g, Rectangle r)
    {
        Image img = Get();
        if (img == null) return;
        float sc = Math.Min((float)r.Width / img.Width, (float)r.Height / img.Height);
        int w = (int)(img.Width * sc), h = (int)(img.Height * sc);
        InterpolationMode old = g.InterpolationMode;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.DrawImage(img, r.X + (r.Width - w) / 2, r.Y + (r.Height - h) / 2, w, h);
        g.InterpolationMode = old;
    }
}