namespace SaglikKapinda.Business.Models;

public class KatalogSatiri
{
    public int IlacId { get; set; }
    public string Ad { get; set; } = "";
    public decimal Fiyat { get; set; }
    public decimal SgkOrani { get; set; }
    public bool ReceteGerekir { get; set; }
}

public class ReceteKalemi
{
    public int IlacId { get; set; }
    public string IlacAdi { get; set; } = "";
    public decimal BirimFiyat { get; set; }
    public int Adet { get; set; }
}

public class ReceteOzeti
{
    public int ReceteId { get; set; }
    public string ReceteNo { get; set; } = "";
    public List<ReceteKalemi> Kalemler { get; set; } = new();
}

public class SiparisOzeti
{
    public string SiparisNo { get; set; } = "";
    public DateTime Tarih { get; set; }
    public string Eczane { get; set; } = "";
    public string Durum { get; set; } = "";
    public decimal Tutar { get; set; }
}

/// <summary>Sipariş verilmeden önce ekranda gösterilen hesap özeti.</summary>
public class SiparisOnizleme
{
    public bool EczaneBulundu { get; set; }
    public string? EczaneAdi { get; set; }
    public double MesafeKm { get; set; }
    public decimal IlacTutari { get; set; }
    public decimal SgkIndirimi { get; set; }
    public decimal TeslimatUcreti { get; set; }
    public decimal OdenecekTutar => IlacTutari - SgkIndirimi + TeslimatUcreti;
    public string? Mesaj { get; set; }
}
