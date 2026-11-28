namespace SaglikKapinda.Entities;

public class Adres
{
    public int Id { get; set; }
    public int VatandasId { get; set; }
    public Vatandas Vatandas { get; set; } = null!;
    public string Baslik { get; set; } = "Ev";
    public string AcikAdres { get; set; } = "";
    public double Enlem { get; set; }
    public double Boylam { get; set; }
}

public class Recete
{
    public int Id { get; set; }
    public string ReceteNo { get; set; } = "";
    public int VatandasId { get; set; }
    public Vatandas Vatandas { get; set; } = null!;
    public DateTime Tarih { get; set; } = DateTime.UtcNow;
    public List<ReceteIlac> Ilaclar { get; set; } = new();
}

public class ReceteIlac
{
    public int ReceteId { get; set; }
    public Recete Recete { get; set; } = null!;
    public int IlacId { get; set; }
    public Ilac Ilac { get; set; } = null!;
    public int Adet { get; set; } = 1;
}

public class Siparis
{
    public int Id { get; set; }
    public string SiparisNo { get; set; } = "";          // örn. TRK-20261113-4587
    public int VatandasId { get; set; }
    public Vatandas Vatandas { get; set; } = null!;
    public int EczaneId { get; set; }
    public Eczane Eczane { get; set; } = null!;
    public int? KuryeId { get; set; }
    public Kurye? Kurye { get; set; }
    public int AdresId { get; set; }
    public Adres Adres { get; set; } = null!;
    public int? ReceteId { get; set; }
    public Recete? Recete { get; set; }

    public SiparisDurumu Durum { get; set; } = SiparisDurumu.Alindi;
    public DateTime OlusturmaZamani { get; set; } = DateTime.UtcNow;
    public DateTime? TeslimZamani { get; set; }

    public decimal IlacTutari { get; set; }
    public decimal SgkIndirimi { get; set; }
    public decimal TeslimatUcreti { get; set; }

    /// <summary>İlaç tutarı − SGK payı + teslimat ücreti.</summary>
    public decimal OdenecekTutar => IlacTutari - SgkIndirimi + TeslimatUcreti;

    public List<SiparisKalemi> Kalemler { get; set; } = new();
}

public class SiparisKalemi
{
    public int Id { get; set; }
    public int SiparisId { get; set; }
    public Siparis Siparis { get; set; } = null!;
    public int IlacId { get; set; }
    public Ilac Ilac { get; set; } = null!;
    public int Adet { get; set; }
    public decimal BirimFiyat { get; set; }
    public decimal SgkOrani { get; set; }
}
