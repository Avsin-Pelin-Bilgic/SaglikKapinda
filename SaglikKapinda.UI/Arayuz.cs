using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace SaglikKapinda.UI;

/// <summary>Ortak renkler ve küçük arayüz yardımcıları.</summary>
public static class Renkler
{
    public static readonly Color Lacivert = Color.FromArgb(21, 52, 110);
    public static readonly Color Mavi = Color.FromArgb(37, 99, 235);
    public static readonly Color AcikGri = Color.FromArgb(244, 247, 252);
    public static readonly Color Gri = Color.FromArgb(100, 116, 139);
    public static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);
    public static readonly Color Yesil = Color.FromArgb(22, 163, 74);
    public static readonly Color Turuncu = Color.FromArgb(234, 138, 14);
}

public static class Arayuz
{
    public static LabelControl Etiket(string metin, float boyut, bool kalin, Color renk, Point konum)
    {
        var etiket = new LabelControl { Text = metin, Location = konum };
        etiket.Appearance.Font = new Font("Segoe UI", boyut, kalin ? FontStyle.Bold : FontStyle.Regular);
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
        return etiket;
    }

    public static SimpleButton AnaButon(string metin, Point konum, Size boyut, Color? arka = null)
    {
        var buton = new SimpleButton { Text = metin, Location = konum, Size = boyut };
        buton.LookAndFeel.UseDefaultLookAndFeel = false;
        buton.LookAndFeel.Style = LookAndFeelStyle.Flat;
        buton.Appearance.BackColor = arka ?? Renkler.Mavi;
        buton.Appearance.ForeColor = Color.White;
        buton.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
        buton.Appearance.Options.UseFont = true;
        buton.Cursor = Cursors.Hand;
        return buton;
    }
}
