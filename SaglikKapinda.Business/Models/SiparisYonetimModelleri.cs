using SaglikKapinda.Entities;

namespace SaglikKapinda.Business.Models;

public class EczaneSiparisSatiri
{
    public int SiparisId { get; set; }
    public string SiparisNo { get; set; } = "";
    public DateTime Zaman { get; set; }
    public string Hasta { get; set; } = "";
    public string Ilaclar { get; set; } = "";
    public decimal Tutar { get; set; }
    public string Kurye { get; set; } = "—";
    public string Durum { get; set; } = "";
    public SiparisDurumu DurumKodu { get; set; }
}

public class KuryeTeslimatSatiri
{
    public int SiparisId { get; set; }
    public string SiparisNo { get; set; } = "";
    public DateTime Zaman { get; set; }
    public string Eczane { get; set; } = "";
    public string Hasta { get; set; } = "";
    public string Adres { get; set; } = "";
    public string Durum { get; set; } = "";
    public SiparisDurumu DurumKodu { get; set; }
}
