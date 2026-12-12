using Microsoft.EntityFrameworkCore;
using SaglikKapinda.Entities;

namespace SaglikKapinda.Data;

public class SaglikKapindaDbContext : DbContext
{
    public SaglikKapindaDbContext(DbContextOptions<SaglikKapindaDbContext> options) : base(options) { }

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Vatandas> Vatandaslar => Set<Vatandas>();
    public DbSet<Eczaci> Eczacilar => Set<Eczaci>();
    public DbSet<Kurye> Kuryeler => Set<Kurye>();
    public DbSet<Yonetici> Yoneticiler => Set<Yonetici>();
    public DbSet<Eczane> Eczaneler => Set<Eczane>();
    public DbSet<Ilac> Ilaclar => Set<Ilac>();
    public DbSet<EczaneStok> EczaneStoklari => Set<EczaneStok>();
    public DbSet<Adres> Adresler => Set<Adres>();
    public DbSet<Recete> Receteler => Set<Recete>();
    public DbSet<ReceteIlac> ReceteIlaclari => Set<ReceteIlac>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisKalemi> SiparisKalemleri => Set<SiparisKalemi>();
    public DbSet<DavetKodu> DavetKodlari => Set<DavetKodu>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Kalıtım: tek tabloda (TPH) 4 kullanıcı türü
        b.Entity<Kullanici>(e =>
        {
            e.ToTable("kullanicilar");
            e.HasDiscriminator<string>("kullanici_turu")
                .HasValue<Vatandas>("Vatandas")
                .HasValue<Eczaci>("Eczaci")
                .HasValue<Kurye>("Kurye")
                .HasValue<Yonetici>("Yonetici");
            e.HasIndex(k => k.Eposta).IsUnique();
            e.Property(k => k.Ad).HasMaxLength(60).IsRequired();
            e.Property(k => k.Soyad).HasMaxLength(60).IsRequired();
            e.Property(k => k.Eposta).HasMaxLength(120).IsRequired();
            e.Property(k => k.SifreHash).HasMaxLength(200).IsRequired();
            e.Ignore(k => k.TamAd);
        });

        b.Entity<Eczane>(e =>
        {
            e.ToTable("eczaneler");
            e.Property(x => x.Ad).HasMaxLength(100).IsRequired();
            e.Property(x => x.Adres).HasMaxLength(250).IsRequired();
        });

        b.Entity<Ilac>(e =>
        {
            e.ToTable("ilaclar");
            e.Property(x => x.Ad).HasMaxLength(150).IsRequired();
            e.Property(x => x.ListeFiyati).HasPrecision(18, 2);
            e.Property(x => x.SgkKarsilamaOrani).HasPrecision(4, 2);
            e.HasIndex(x => x.Barkod).IsUnique();
        });

        b.Entity<EczaneStok>(e =>
        {
            e.ToTable("eczane_stoklari");
            e.HasKey(x => new { x.EczaneId, x.IlacId });
            e.Ignore(x => x.KritikMi);
        });

        b.Entity<ReceteIlac>(e =>
        {
            e.ToTable("recete_ilaclari");
            e.HasKey(x => new { x.ReceteId, x.IlacId });
        });

        b.Entity<Recete>(e =>
        {
            e.ToTable("receteler");
            e.HasIndex(x => x.ReceteNo).IsUnique();
            e.Property(x => x.ReceteNo).HasMaxLength(30).IsRequired();
        });

        b.Entity<Adres>().ToTable("adresler");

        b.Entity<Siparis>(e =>
        {
            e.ToTable("siparisler");
            e.HasIndex(x => x.SiparisNo).IsUnique();
            e.Property(x => x.SiparisNo).HasMaxLength(30).IsRequired();
            e.Property(x => x.IlacTutari).HasPrecision(18, 2);
            e.Property(x => x.SgkIndirimi).HasPrecision(18, 2);
            e.Property(x => x.TeslimatUcreti).HasPrecision(18, 2);
            e.Ignore(x => x.OdenecekTutar);
            e.HasMany(x => x.Kalemler).WithOne(k => k.Siparis)
                .HasForeignKey(k => k.SiparisId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<SiparisKalemi>(e =>
        {
            e.ToTable("siparis_kalemleri");
            e.Property(x => x.BirimFiyat).HasPrecision(18, 2);
            e.Property(x => x.SgkOrani).HasPrecision(4, 2);
        });

        b.Entity<DavetKodu>(e =>
        {
            e.ToTable("davet_kodlari");
            e.HasIndex(x => x.Kod).IsUnique();
            e.Property(x => x.Kod).HasMaxLength(20).IsRequired();
        });

        // Başlangıç verisi (test için): 2 eczane, 3 ilaç, stok
        b.Entity<Eczane>().HasData(
            new Eczane { Id = 1, Ad = "Papatya Eczanesi", Adres = "Cumhuriyet Mah., Elazığ", Enlem = 38.6748, Boylam = 39.2226 },
            new Eczane { Id = 2, Ad = "Gül Eczanesi", Adres = "Çaydaçıra Mah., Elazığ", Enlem = 38.6810, Boylam = 39.2010 });

        b.Entity<Ilac>().HasData(
            new Ilac { Id = 1, Ad = "Paracetamol 500 mg", Barkod = "8690000000011", ListeFiyati = 45.00m, SgkKarsilamaOrani = 0.80m, ReceteGerektirir = false },
            new Ilac { Id = 2, Ad = "Augmentin 1000 mg", Barkod = "8690000000028", ListeFiyati = 210.00m, SgkKarsilamaOrani = 0.80m },
            new Ilac { Id = 3, Ad = "Vitamin D 50.000 IU", Barkod = "8690000000035", ListeFiyati = 120.00m, SgkKarsilamaOrani = 0.00m, ReceteGerektirir = false });

        b.Entity<EczaneStok>().HasData(
            new { EczaneId = 1, IlacId = 1, Adet = 85, KritikSeviye = 10 },
            new { EczaneId = 1, IlacId = 2, Adet = 6, KritikSeviye = 10 },
            new { EczaneId = 1, IlacId = 3, Adet = 40, KritikSeviye = 10 },
            new { EczaneId = 2, IlacId = 1, Adet = 60, KritikSeviye = 10 },
            new { EczaneId = 2, IlacId = 2, Adet = 25, KritikSeviye = 10 });

        // Silme güvenliği: sipariş/stok geçmişi yanlışlıkla zincirleme silinmesin
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
        {
            var t = fk.DeclaringEntityType.ClrType;
            if (t == typeof(SiparisKalemi) || t == typeof(ReceteIlac)) continue;
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
