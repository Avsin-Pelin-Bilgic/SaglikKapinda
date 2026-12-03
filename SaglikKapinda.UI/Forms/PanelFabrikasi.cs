using SaglikKapinda.Entities;

namespace SaglikKapinda.UI.Forms;

/// <summary>Giriş yapan kullanıcının rolüne göre doğru paneli üretir.</summary>
public static class PanelFabrikasi
{
    public static PanelFormuTabani Olustur(Kullanici kullanici) => kullanici switch
    {
        Vatandas => new VatandasPanelFormu(kullanici),
        Eczaci => new EczanePanelFormu(kullanici),
        Kurye => new KuryePanelFormu(kullanici),
        Yonetici => new YoneticiPanelFormu(kullanici),
        _ => throw new NotSupportedException("Bilinmeyen kullanıcı türü.")
    };
}
