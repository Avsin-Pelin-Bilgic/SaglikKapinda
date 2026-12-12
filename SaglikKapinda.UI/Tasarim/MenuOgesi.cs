using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SaglikKapinda.UI.Tasarim;

/// <summary>Yan menü öğesi: simge + yazı. Seçiliyken lacivert yuvarlak zemin, üzerine gelince açık gri zemin.</summary>
public class MenuOgesi : Control
{
    private bool _secili;
    private bool _ustunde;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Ikon { get; set; } = "";

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Metin { get; set; } = "";

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Secili
    {
        get => _secili;
        set { _secili = value; Invalidate(); }
    }

    public MenuOgesi()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        Height = 48;
    }

    protected override void OnMouseEnter(EventArgs e) { _ustunde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _ustunde = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var kutu = new Rectangle(12, 4, Width - 24, Height - 8);
        if (_secili)
        {
            using var yol = Cizim.YuvarlakDikdortgen(kutu, 10);
            using var firca = new SolidBrush(Renkler.Lacivert);
            g.FillPath(firca, yol);
        }
        else if (_ustunde)
        {
            using var yol = Cizim.YuvarlakDikdortgen(kutu, 10);
            using var firca = new SolidBrush(Renkler.AcikGri);
            g.FillPath(firca, yol);
        }

        var yaziRengi = _secili ? Color.White : Color.FromArgb(0x53, 0x65, 0x6A);
        var ikonRengi = _secili ? Color.White : Renkler.Mavi;

        using var ikonFontu = Simgeler.SimgeFontu(13);
        TextRenderer.DrawText(g, Ikon, ikonFontu, new Rectangle(24, 0, 32, Height), ikonRengi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        using var yaziFontu = new Font("Segoe UI", 10.5f, _secili ? FontStyle.Bold : FontStyle.Regular);
        TextRenderer.DrawText(g, Metin, yaziFontu, new Rectangle(64, 0, Width - 72, Height), yaziRengi,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
    }
}