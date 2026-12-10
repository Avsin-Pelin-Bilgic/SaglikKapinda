using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SaglikKapinda.UI.Tasarim;

/// <summary>Yuvarlak köşeli, ince çerçeveli beyaz kart. Tüm "kart" görünümlerinin temeli.</summary>
public class KartPaneli : Panel
{
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Yaricap { get; set; } = 14;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Zemin { get; set; } = Color.White;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Cerceve { get; set; } = Color.FromArgb(226, 232, 240);

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ArkaPlan { get; set; } = Renkler.AcikGri;

    public KartPaneli()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaintBackground(PaintEventArgs e) => e.Graphics.Clear(ArkaPlan);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var alan = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = Cizim.YuvarlakDikdortgen(alan, Yaricap);
        using var zemin = new SolidBrush(Zemin);
        using var kalem = new Pen(Cerceve);
        g.FillPath(zemin, yol);
        g.DrawPath(kalem, yol);
    }
}
