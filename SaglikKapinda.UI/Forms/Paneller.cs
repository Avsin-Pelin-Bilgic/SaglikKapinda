using SaglikKapinda.Entities;

namespace SaglikKapinda.UI.Forms;

// Çok biçimlilik: her rol aynı tabanı kullanır, kendi başlığını ve ana ekranını bildirir.

public class VatandasPanelFormu : PanelFormuTabani
{
    public VatandasPanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi => "Vatandaş Paneli";
    protected override Control? IcerikOlustur() => new VatandasSiparisKontrolu(Kullanici.Id);
}

public class EczanePanelFormu : PanelFormuTabani
{
    public EczanePanelFormu(Kullanici kullanici) : base(kullanici) { }

    protected override string PanelAdi =>
        Kullanici is Eczaci { Eczane: not null } e ? $"Eczane Paneli · {e.Eczane.Ad}" : "Eczane Paneli";

    protected override Control? IcerikOlustur() =>
        Kullanici is Eczaci e ? new EczaneAnaKontrolu(e.EczaneId, e.Eczane?.Ad ?? "Eczane") : null;
}

public class KuryePanelFormu : PanelFormuTabani
{
    public KuryePanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi => "Kurye Paneli";
    protected override Control? IcerikOlustur() => new KuryeTeslimatKontrolu(Kullanici.Id);
}

public class YoneticiPanelFormu : PanelFormuTabani
{
    public YoneticiPanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi => "Yönetici Paneli";
}
