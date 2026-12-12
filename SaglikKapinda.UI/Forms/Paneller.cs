using SaglikKapinda.Entities;
using SaglikKapinda.UI.Tasarim;

namespace SaglikKapinda.UI.Forms;

// Çok biçimlilik: her rol aynı kabuğu kullanır, kendi başlığını ve sayfalarını bildirir.

public class VatandasPanelFormu : PanelFormuTabani
{
    public VatandasPanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi => "Vatandaş Paneli";

    protected override IReadOnlyList<SayfaTanimi> Sayfalar() => new[]
    {
        new SayfaTanimi("Sipariş Ver", Simgeler.Sepet, () => new VatandasSiparisKontrolu(Kullanici.Id))
    };
}

public class EczanePanelFormu : PanelFormuTabani
{
    public EczanePanelFormu(Kullanici kullanici) : base(kullanici) { }

    protected override string PanelAdi =>
        Kullanici is Eczaci { Eczane: not null } e ? $"Eczane Paneli · {e.Eczane.Ad}" : "Eczane Paneli";

    protected override IReadOnlyList<SayfaTanimi> Sayfalar()
    {
        if (Kullanici is not Eczaci eczaci) return Array.Empty<SayfaTanimi>();
        int eczaneId = eczaci.EczaneId;
        string eczaneAdi = eczaci.Eczane?.Ad ?? "Eczane";
        return new[]
        {
            new SayfaTanimi("Gelen Siparişler", Simgeler.Sepet, () => new EczaneSiparisKontrolu(eczaneId)),
            new SayfaTanimi("Stok Yönetimi", Simgeler.Belge, () => new StokYonetimiKontrolu(eczaneId, eczaneAdi))
        };
    }
}

public class KuryePanelFormu : PanelFormuTabani
{
    public KuryePanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi => "Kurye Paneli";

    protected override IReadOnlyList<SayfaTanimi> Sayfalar() => new[]
    {
        new SayfaTanimi("Teslimatlarım", Simgeler.Konum, () => new KuryeTeslimatKontrolu(Kullanici.Id))
    };
}

public class YoneticiPanelFormu : PanelFormuTabani
{
    public YoneticiPanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi => "Yönetici Paneli";

    protected override IReadOnlyList<SayfaTanimi> Sayfalar() => new[]
    {
        new SayfaTanimi("Genel Bakış", Simgeler.Grafik, () => new YoneticiGenelBakisKontrolu()),
        new SayfaTanimi("Kullanıcılar", Simgeler.Kullanicilar, () => new KullaniciYonetimKontrolu(Kullanici.Id)),
        new SayfaTanimi("Hesap Davetleri", Simgeler.Belge, () => new DavetYonetimKontrolu(Kullanici.Id))
    };
}
