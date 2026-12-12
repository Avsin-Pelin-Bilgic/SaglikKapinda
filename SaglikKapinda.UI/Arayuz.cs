using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace SaglikKapinda.UI;

/// <summary>Ortak renkler (onaylanan tasarım paleti) ve küçük arayüz yardımcıları.</summary>
public static class Renkler
{
    public static readonly Color Lacivert = Color.FromArgb(0x30, 0x3D, 0x68); // ana renk
    public static readonly Color Mavi = Color.FromArgb(0x65, 0x77, 0xA8);     // ikincil
    public static readonly Color Vurgu = Color.FromArgb(0xD6, 0x8B, 0x68);    // aktif sekme çizgisi
    public static readonly Color AcikGri = Color.FromArgb(0xF1, 0xF2, 0xF8);  // arka plan
    public static readonly Color Gri = Color.FromArgb(0x71, 0x80, 0x87);      // yardımcı metin
    public static readonly Color Kirmizi = Color.FromArgb(0xC6, 0x5C, 0x67);  // hata
    public static readonly Color Yesil = Color.FromArgb(0x34, 0x86, 0x6E);    // başarı
    public static readonly Color Turuncu = Color.FromArgb(0xD6, 0x9A, 0x3A);  // uyarı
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
        buton.Appearance.BackColor = arka ?? Renkler.Lacivert;
        buton.Appearance.ForeColor = Color.White;
        buton.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
        buton.Appearance.Options.UseFont = true;
        buton.Cursor = Cursors.Hand;
        return buton;
    }
}
