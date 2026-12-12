namespace SaglikKapinda.Entities;

/// <summary>Soyut taban sınıf: kalıtım + kapsülleme (doğrulamalı property'ler).</summary>
public abstract class Kullanici
{
    private string _ad = "";
    private string _soyad = "";
    private string _eposta = "";

    public int Id { get; set; }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Ad boş olamaz.");
            _ad = value.Trim();
        }
    }

    public string Soyad
    {
        get => _soyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Soyad boş olamaz.");
            _soyad = value.Trim();
        }
    }

    public string Eposta
    {
        get => _eposta;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
            _eposta = value.Trim().ToLowerInvariant();
        }
    }

    /// <summary>Parola asla düz metin saklanmaz; hash tutulur.</summary>
    public string SifreHash { get; set; } = "";
    public string? Telefon { get; set; }
    public bool Aktif { get; set; } = true;
    public DateTime KayitTarihi { get; set; } = DateTime.UtcNow;

    public string TamAd => $"{Ad} {Soyad}";

    /// <summary>Her alt sınıf kendi rolünü bildirir (çok biçimlilik).</summary>
    public abstract Rol Rol { get; }
}

public class Vatandas : Kullanici
{
    public override Rol Rol => Rol.Vatandas;
    /// <summary>Kişi SGK kapsamında mı? İlaç indirimi bu bilgiye göre uygulanır.</summary>
    public bool SgkVar { get; set; }
    public List<Adres> Adresler { get; set; } = new();
    public List<Recete> Receteler { get; set; } = new();
    public List<Siparis> Siparisler { get; set; } = new();
}

public class Eczaci : Kullanici
{
    public override Rol Rol => Rol.Eczaci;
    public int EczaneId { get; set; }
    public Eczane Eczane { get; set; } = null!;
}

public class Kurye : Kullanici
{
    public override Rol Rol => Rol.Kurye;
    public KuryeDurumu Durum { get; set; } = KuryeDurumu.Cevrimdisi;
    public double? SonEnlem { get; set; }
    public double? SonBoylam { get; set; }
    public double Puan { get; set; } = 5.0;
    public List<Siparis> Siparisler { get; set; } = new();
}

public class Yonetici : Kullanici
{
    public override Rol Rol => Rol.Yonetici;
}
