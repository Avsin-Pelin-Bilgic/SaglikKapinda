namespace SaglikKapinda.Business.Models;

public class YoneticiOzeti
{
    public int VatandasSayisi { get; set; }
    public int KuryeSayisi { get; set; }
    public int EczaneSayisi { get; set; }
    public int AktifEczaneSayisi { get; set; }
    public int BugunSiparis { get; set; }
    public decimal BugunCiro { get; set; }
    public int BekleyenSiparis { get; set; }
    public int TeslimEdilen { get; set; }
    public int Iptal { get; set; }

    public double BasariOrani =>
        TeslimEdilen + Iptal == 0 ? 0 : (double)TeslimEdilen / (TeslimEdilen + Iptal);
}

public class EczaneOzetSatiri
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Adres { get; set; } = "";
    public bool Aktif { get; set; }
    public int SiparisSayisi { get; set; }
    public int StokCesidi { get; set; }
    public int KritikStok { get; set; }
}

public class KullaniciSatiri
{
    public int Id { get; set; }
    public string TamAd { get; set; } = "";
    public string Eposta { get; set; } = "";
    public string Rol { get; set; } = "";
    public bool Aktif { get; set; }
    public string Durum => Aktif ? "Aktif" : "Pasif";
}
