using System.Drawing.Drawing2D;

namespace SaglikKapinda.UI.Tasarim;

public static class Cizim
{
    /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu (kartlar ve menü düğmeleri için).</summary>
    public static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
    {
        int d = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, d, d, 180, 90);
        yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
