namespace SaglikKapinda.UI.Tasarim;

/// <summary>Windows'un yerleşik simge yazı tipindeki (Segoe Fluent Icons / MDL2 Assets) karakterler.</summary>
public static class Simgeler
{
    public const string Ev = "\uE80F";
    public const string Sepet = "\uE7BF";
    public const string Kullanicilar = "\uE716";
    public const string Ayarlar = "\uE713";
    public const string Uyari = "\uE7BA";
    public const string Onay = "\uE73E";
    public const string Saat = "\uE121";
    public const string Konum = "\uE81D";
    public const string Belge = "\uE8A5";
    public const string Grafik = "\uE9D2";
    public const string Cikis = "\uE7E8";
    public const string Para = "₺";

    private static readonly string Aile =
        FontFamily.Families.Any(f => f.Name == "Segoe Fluent Icons") ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";

    public static Font SimgeFontu(float boyut) => new(Aile, boyut, FontStyle.Regular, GraphicsUnit.Point);

    /// <summary>Özel kullanım alanındaki karakterler simge sayılır, diğerleri (örn. ₺) düz yazı olarak çizilir.</summary>
    public static bool SimgeMi(string ikon) => ikon.Length > 0 && ikon[0] >= '\uE000' && ikon[0] <= '\uF8FF';
}
