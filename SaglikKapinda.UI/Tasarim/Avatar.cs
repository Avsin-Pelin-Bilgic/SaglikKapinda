using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SaglikKapinda.UI.Tasarim;

/// <summary>Kullanıcının baş harfini gösteren yuvarlak simge.</summary>
public class Avatar : Control
{
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Harf { get; set; } = "?";

    public Avatar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(42, 42);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var firca = new SolidBrush(Renkler.Mavi);
        g.FillEllipse(firca, 0, 0, Width - 1, Height - 1);
        using var font = new Font("Segoe UI", 12, FontStyle.Bold);
        TextRenderer.DrawText(g, Harf, font, new Rectangle(0, 0, Width, Height), Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}
