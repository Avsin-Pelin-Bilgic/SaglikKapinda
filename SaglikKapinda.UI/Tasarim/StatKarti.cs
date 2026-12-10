using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SaglikKapinda.UI.Tasarim;

/// <summary>Özet kartı: solda renkli simge dairesi, sağda başlık, büyük değer ve küçük açıklama.</summary>
public class StatKarti : KartPaneli
{
    private readonly string _baslik;
    private readonly string _ikon;
    private readonly Color _vurgu;
    private string _deger = "—";
    private string _alt = "";
    private Color _altRenk = Renkler.Gri;

    public StatKarti(string baslik, string ikon, Color vurgu)
    {
        _baslik = baslik;
        _ikon = ikon;
        _vurgu = vurgu;
        Height = 100;
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Deger { get => _deger; set { _deger = value; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Alt { get => _alt; set { _alt = value; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color AltRenk { get => _altRenk; set { _altRenk = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Simge dairesi (vurgu renginin açık tonu)
        var daire = new Rectangle(20, (Height - 54) / 2, 54, 54);
        using (var fircaDaire = new SolidBrush(Color.FromArgb(34, _vurgu)))
            g.FillEllipse(fircaDaire, daire);

        using var ikonFontu = Simgeler.SimgeMi(_ikon)
            ? Simgeler.SimgeFontu(20)
            : new Font("Segoe UI", 18, FontStyle.Bold);
        TextRenderer.DrawText(g, _ikon, ikonFontu, daire, _vurgu,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        // Yazılar
        using var baslikFontu = new Font("Segoe UI", 9.5f);
        using var degerFontu = new Font("Segoe UI", 19, FontStyle.Bold);
        using var altFontu = new Font("Segoe UI", 8.5f);
        TextRenderer.DrawText(g, _baslik, baslikFontu, new Point(88, 14), Renkler.Gri, TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, _deger, degerFontu, new Point(88, 34), Renkler.Lacivert, TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, _alt, altFontu, new Point(88, Height - 26), _altRenk, TextFormatFlags.NoPadding);
    }
}
