using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Business.Services;
using SaglikKapinda.UI.Tasarim;

namespace SaglikKapinda.UI.Forms;

/// <summary>Yönetici "Genel Bakış": özet kartları ve eczane listesi.</summary>
public class YoneticiGenelBakisKontrolu : XtraUserControl
{
    private readonly StatKarti _kartVatandas = new("Kayıtlı Vatandaş", Simgeler.Kullanicilar, Renkler.Mavi);
    private readonly StatKarti _kartEczane = new("Aktif Eczane", Simgeler.Ev, Renkler.Yesil);
    private readonly StatKarti _kartSiparis = new("Bugünkü Sipariş", Simgeler.Sepet, Renkler.Turuncu);
    private readonly StatKarti _kartBasari = new("Teslim Başarı Oranı", Simgeler.Onay, Renkler.Yesil);
    private readonly GridControl _grid = new();
    private readonly GridView _view;
    private readonly BindingList<EczaneOzetSatiri> _veri = new();

    public YoneticiGenelBakisKontrolu()
    {
        BackColor = Renkler.AcikGri;
        Padding = new Padding(28, 24, 28, 22);

        var kartSatiri = new TableLayoutPanel
        {
            Dock = DockStyle.Top, Height = 104, ColumnCount = 4, RowCount = 1, BackColor = Renkler.AcikGri
        };
        for (int i = 0; i < 4; i++) kartSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        kartSatiri.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var kartlar = new[] { _kartVatandas, _kartEczane, _kartSiparis, _kartBasari };
        for (int i = 0; i < kartlar.Length; i++)
        {
            kartlar[i].Dock = DockStyle.Fill;
            kartlar[i].Margin = new Padding(0, 0, i < kartlar.Length - 1 ? 16 : 0, 0);
            kartSatiri.Controls.Add(kartlar[i], i, 0);
        }

        var bosluk = new Panel { Dock = DockStyle.Top, Height = 20, BackColor = Renkler.AcikGri };

        var baslik = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Renkler.AcikGri };
        baslik.Controls.Add(Arayuz.Etiket("Eczaneler", 13, true, Renkler.Lacivert, new Point(0, 8)));

        _view = GridYardimcisi.Kur(_grid, _veri);
        GridYardimcisi.Kolon(_view, "Ad", "Eczane", 0, 220);
        GridYardimcisi.Kolon(_view, "Adres", "Adres", 1, 320);
        GridYardimcisi.Kolon(_view, "SiparisSayisi", "Toplam Sipariş", 2, 130);
        GridYardimcisi.Kolon(_view, "StokCesidi", "Stok Çeşidi", 3, 110);
        GridYardimcisi.Kolon(_view, "KritikStok", "Kritik Stok", 4, 110);
        GridYardimcisi.Gizle(_view, "Id", "Aktif");

        Controls.Add(_grid);
        Controls.Add(baslik);
        Controls.Add(bosluk);
        Controls.Add(kartSatiri);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await YenileAsync();
    }

    private async Task YenileAsync()
    {
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var servis = new YoneticiServisi(db);
            var ozet = await servis.OzetAsync();
            var eczaneler = await servis.EczanelerAsync();

            _kartVatandas.Deger = ozet.VatandasSayisi.ToString();
            _kartVatandas.Alt = $"{ozet.KuryeSayisi} kurye kayıtlı";

            _kartEczane.Deger = ozet.AktifEczaneSayisi.ToString();
            _kartEczane.Alt = $"{ozet.EczaneSayisi} eczaneden";

            _kartSiparis.Deger = ozet.BugunSiparis.ToString();
            _kartSiparis.Alt = $"{ozet.BugunCiro:N0} TL ciro · {ozet.BekleyenSiparis} bekliyor";

            _kartBasari.Deger = $"%{ozet.BasariOrani * 100:N0}";
            _kartBasari.Alt = $"{ozet.TeslimEdilen} teslim · {ozet.Iptal} iptal";

            _veri.Clear();
            foreach (var satir in eczaneler) _veri.Add(satir);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Yönetici verileri yüklenemedi.\n\n" + ex.Message, "SağlıkKapında",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

/// <summary>Yönetici "Kullanıcılar": hesap listesi, pasife alma ve aktifleştirme.</summary>
public class KullaniciYonetimKontrolu : XtraUserControl
{
    private readonly int _yoneticiId;
    private readonly GridControl _grid = new();
    private readonly GridView _view;
    private readonly BindingList<KullaniciSatiri> _veri = new();

    public KullaniciYonetimKontrolu(int yoneticiId)
    {
        _yoneticiId = yoneticiId;
        BackColor = Renkler.AcikGri;
        Padding = new Padding(28, 24, 28, 22);

        var ust = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Renkler.AcikGri };
        ust.Controls.Add(Arayuz.Etiket("Kullanıcılar", 20, true, Renkler.Lacivert, new Point(0, 0)));
        ust.Controls.Add(Arayuz.Etiket("Pasife alınan hesaplar giriş yapamaz.", 10, false, Renkler.Gri, new Point(2, 46)));

        var arac = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Renkler.AcikGri };
        var btnDurum = Arayuz.AnaButon("Aktif / Pasif Yap", new Point(0, 8), new Size(190, 40), Renkler.Turuncu);
        btnDurum.Click += async (_, _) => await DurumDegistirAsync();
        var btnYenile = Arayuz.AnaButon("Yenile", new Point(202, 8), new Size(100, 40), Renkler.Gri);
        btnYenile.Click += async (_, _) => await YenileAsync();
        arac.Controls.Add(btnDurum);
        arac.Controls.Add(btnYenile);

        _view = GridYardimcisi.Kur(_grid, _veri);
        GridYardimcisi.Kolon(_view, "TamAd", "Ad Soyad", 0, 220);
        GridYardimcisi.Kolon(_view, "Eposta", "E-posta", 1, 300);
        GridYardimcisi.Kolon(_view, "Rol", "Rol", 2, 140);
        GridYardimcisi.Kolon(_view, "Durum", "Durum", 3, 120);
        GridYardimcisi.Gizle(_view, "Id", "Aktif");

        Controls.Add(_grid);
        Controls.Add(arac);
        Controls.Add(ust);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await YenileAsync();
    }

    private async Task YenileAsync()
    {
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var liste = await new YoneticiServisi(db).KullanicilarAsync();
            _veri.Clear();
            foreach (var satir in liste) _veri.Add(satir);
        }
        catch (Exception ex)
        {
            Uyari("Kullanıcılar yüklenemedi.\n\n" + ex.Message);
        }
    }

    private async Task DurumDegistirAsync()
    {
        if (_view.GetFocusedRow() is not KullaniciSatiri satir)
        {
            Uyari("Önce listeden bir kullanıcı seçiniz.");
            return;
        }

        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            await new YoneticiServisi(db).AktifDegistirAsync(satir.Id, _yoneticiId);
        }
        catch (IsKuraliException ex)
        {
            Uyari(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            Uyari("İşlem yapılamadı.\n\n" + ex.Message);
            return;
        }
        await YenileAsync();
    }

    private static void Uyari(string mesaj) =>
        XtraMessageBox.Show(mesaj, "SağlıkKapında", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
