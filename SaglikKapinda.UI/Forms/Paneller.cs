using SaglikKapinda.Entities;

namespace SaglikKapinda.UI.Forms;

// Çok biçimlilik: her rol aynı tabanı kullanır, kendi başlığını bildirir.

public class VatandasPanelFormu : PanelFormuTabani
{
    public VatandasPanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi => "Vatandaş Paneli";
}

public class EczanePanelFormu : PanelFormuTabani
{
    public EczanePanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi =>
        Kullanici is Eczaci { Eczane: not null } e ? $"Eczane Paneli · {e.Eczane.Ad}" : "Eczane Paneli";
}

public class KuryePanelFormu : PanelFormuTabani
{
    public KuryePanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi => "Kurye Paneli";
}

public class YoneticiPanelFormu : PanelFormuTabani
{
    public YoneticiPanelFormu(Kullanici kullanici) : base(kullanici) { }
    protected override string PanelAdi => "Yönetici Paneli";
}
