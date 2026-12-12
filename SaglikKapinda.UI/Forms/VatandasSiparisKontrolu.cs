using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Business.Services;

namespace SaglikKapinda.UI.Forms;

public class SepetSatiri
{
    public int IlacId { get; set; }
    public string IlacAdi { get; set; } = "";
    public decimal BirimFiyat { get; set; }
    public int Adet { get; set; } = 1;
    public decimal Tutar => BirimFiyat * Adet;
}

public class AdresSecenegi
{
    public int Id { get; set; }
    public string Metin { get; set; } = "";
}

/// <summary>Vatandaş paneli: ilaç seç / reçete yükle → en yakın eczane ve tutar canlı hesaplanır → sipariş ver.</summary>
public class VatandasSiparisKontrolu : XtraUserControl
{
    private readonly int _vatandasId;
    private readonly BindingList<KatalogSatiri> _katalog = new();
    private readonly BindingList<SepetSatiri> _sepet = new();
    private readonly BindingList<SiparisOzeti> _siparisler = new();

    private readonly GridControl _katalogGrid = new();
    private readonly GridControl _sepetGrid = new();
    private readonly GridControl _siparisGrid = new();
    private GridView _katalogView = null!;
    private GridView _sepetView = null!;
    private GridView _siparisView = null!;

    private readonly TextEdit _txtRecete = new();
    private readonly LookUpEdit _adres = new();
    private LabelControl _lblReceteDurum = null!;
    private LabelControl _lblEczane = null!, _lblMesafe = null!, _lblIlac = null!, _lblSgk = null!,
                         _lblTeslimat = null!, _lblOdenecek = null!, _lblMesaj = null!;
    private SimpleButton _btnSiparis = null!, _btnYeni = null!, _btnListe = null!;
    private Panel _sayfaSiparis = null!, _sayfaListe = null!;

    private int? _receteId;
    private SiparisOnizleme? _son;
    private int _hesapSayisi;

    public VatandasSiparisKontrolu(int vatandasId)
    {
        _vatandasId = vatandasId;
        BackColor = Renkler.AcikGri;
        Padding = new Padding(28, 22, 28, 22);
        Kur();
    }

    // ------------------------------------------------------------------ ARAYÜZ
    private void Kur()
    {
        // Üst başlık + sayfa düğmeleri
        var ust = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Renkler.AcikGri };
        ust.Controls.Add(Arayuz.Etiket("Sipariş Ver", 20, true, Renkler.Lacivert, new Point(0, 0)));
        _btnYeni = Arayuz.AnaButon("Yeni Sipariş", new Point(0, 50), new Size(150, 38));
        _btnListe = Arayuz.AnaButon("Siparişlerim", new Point(160, 50), new Size(150, 38), Renkler.Gri);
        _btnYeni.Click += (_, _) => SayfaGoster(true);
        _btnListe.Click += async (_, _) => { SayfaGoster(false); await SiparisleriYukleAsync(); };
        ust.Controls.AddRange(new Control[] { _btnYeni, _btnListe });

        _sayfaSiparis = new Panel { Dock = DockStyle.Fill, BackColor = Renkler.AcikGri };
        _sayfaListe = new Panel { Dock = DockStyle.Fill, BackColor = Renkler.AcikGri, Visible = false };

        KurSiparisSayfasi();
        KurListeSayfasi();

        Controls.Add(_sayfaListe);
        Controls.Add(_sayfaSiparis);
        Controls.Add(ust);
    }

    private void KurSiparisSayfasi()
    {
        // ----- Sol: ilaç kataloğu -----
        var sol = new Panel { Dock = DockStyle.Fill, BackColor = Renkler.AcikGri };
        _katalogView = GridKur(_katalogGrid, _katalog);
        AlanlariEkle(_katalogView, "IlacId", "Ad", "Fiyat", "SgkOrani", "ReceteGerekir");
        Kolon(_katalogView, "Ad", "İlaç", false, 0);
        Kolon(_katalogView, "Fiyat", "Fiyat (TL)", false, 1, "N2");
        Kolon(_katalogView, "SgkOrani", "SGK Oranı", false, 2, "P0");
        Kolon(_katalogView, "ReceteGerekir", "Reçeteli", false, 3);
        Gizle(_katalogView, "IlacId");
        _katalogView.OptionsView.ColumnAutoWidth = false;
        Genislik(_katalogView, "Ad", 250);
        Genislik(_katalogView, "Fiyat", 120);
        Genislik(_katalogView, "SgkOrani", 110);
        Genislik(_katalogView, "ReceteGerekir", 110);
        _katalogView.OptionsFind.AlwaysVisible = true;
        _katalogView.OptionsFind.FindNullPrompt = "İlaç adı ara...";
        _katalogView.OptionsBehavior.Editable = false;
        _katalogView.DoubleClick += async (_, _) =>
        {
            var hit = _katalogView.CalcHitInfo(_katalogGrid.PointToClient(Control.MousePosition));
            if (hit.InRow) await SepeteEkleAsync();
        };

        var solBaslik = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = Renkler.AcikGri };
        solBaslik.Controls.Add(Arayuz.Etiket("İlaç Kataloğu", 13, true, Renkler.Lacivert, new Point(0, 4)));
        var solAlt = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Renkler.AcikGri };
        var btnEkle = Arayuz.AnaButon("Sepete Ekle  →", new Point(0, 10), new Size(180, 40));
        btnEkle.Click += async (_, _) => await SepeteEkleAsync();
        solAlt.Controls.Add(btnEkle);
        solAlt.Controls.Add(Arayuz.Etiket("İpucu: listede bir ilaca çift tıklayarak da ekleyebilirsiniz.", 9, false, Renkler.Gri, new Point(196, 20)));

        sol.Controls.Add(_katalogGrid);
        sol.Controls.Add(solAlt);
        sol.Controls.Add(solBaslik);

        // ----- Sağ: reçete, adres, sepet, özet -----
        var sag = new Panel { Dock = DockStyle.Right, Width = 500, BackColor = Renkler.AcikGri, Padding = new Padding(20, 0, 0, 0) };

        var sagUst = new Panel { Dock = DockStyle.Top, Height = 150, BackColor = Renkler.AcikGri };
        sagUst.Controls.Add(Arayuz.Etiket("Reçetem", 10, true, Renkler.Lacivert, new Point(0, 0)));
        _txtRecete.Location = new Point(0, 24);
        _txtRecete.Width = 280;
        _txtRecete.Properties.NullValuePrompt = "Reçete no (örn. RCT-1001)";
        _txtRecete.Properties.NullValuePromptShowForEmptyValue = true;
        sagUst.Controls.Add(_txtRecete);
        var btnRecete = Arayuz.AnaButon("Reçeteyi Yükle", new Point(290, 22), new Size(170, 32));
        btnRecete.Click += async (_, _) => await ReceteYukleAsync();
        sagUst.Controls.Add(btnRecete);
        var btnFoto = Arayuz.AnaButon("Fotoğraftan Oku", new Point(290, 56), new Size(170, 28), Renkler.Gri);
        btnFoto.Click += async (_, _) => await FotografdanOkuAsync();
        sagUst.Controls.Add(btnFoto);
        _lblReceteDurum = Arayuz.Etiket("", 9, false, Renkler.Yesil, new Point(0, 56));
        sagUst.Controls.Add(_lblReceteDurum);

        sagUst.Controls.Add(Arayuz.Etiket("Teslimat adresi", 10, true, Renkler.Lacivert, new Point(0, 86)));
        _adres.Location = new Point(0, 110);
        _adres.Width = 460;
        _adres.Properties.DisplayMember = "Metin";
        _adres.Properties.ValueMember = "Id";
        _adres.Properties.Columns.Add(new LookUpColumnInfo("Metin", "Adres"));
        _adres.Properties.ShowHeader = false;
        _adres.Properties.NullText = "Adres seçin...";
        _adres.EditValueChanged += async (_, _) => await HesaplaAsync();
        sagUst.Controls.Add(_adres);

        var sepetBaslik = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Renkler.AcikGri };
        sepetBaslik.Controls.Add(Arayuz.Etiket("Sepetim", 13, true, Renkler.Lacivert, new Point(0, 8)));
        var btnCikar = Arayuz.AnaButon("Çıkar", new Point(270, 6), new Size(90, 32), Renkler.Gri);
        btnCikar.Click += async (_, _) => await SecileniCikarAsync();
        var btnTemizle = Arayuz.AnaButon("Temizle", new Point(370, 6), new Size(90, 32), Renkler.Kirmizi);
        btnTemizle.Click += (_, _) => SepetiTemizle();
        sepetBaslik.Controls.AddRange(new Control[] { btnCikar, btnTemizle });

        _sepetView = GridKur(_sepetGrid, _sepet);
        AlanlariEkle(_sepetView, "IlacId", "IlacAdi", "BirimFiyat", "Adet", "Tutar");
        Kolon(_sepetView, "IlacAdi", "İlaç", false, 0);
        Kolon(_sepetView, "BirimFiyat", "Birim (TL)", false, 1, "N2");
        Kolon(_sepetView, "Adet", "Adet", true, 2);
        Kolon(_sepetView, "Tutar", "Tutar (TL)", false, 3, "N2");
        Gizle(_sepetView, "IlacId");
        _sepetView.OptionsView.ColumnAutoWidth = false;
        Genislik(_sepetView, "IlacAdi", 170);
        Genislik(_sepetView, "BirimFiyat", 110);
        Genislik(_sepetView, "Adet", 70);
        Genislik(_sepetView, "Tutar", 110);
        _sepetView.OptionsBehavior.Editable = true;
        _sepetView.ValidateRow += (_, e) =>
        {
            if (e.Row is SepetSatiri satir && satir.Adet < 1)
            {
                e.Valid = false;
                e.ErrorText = "Adet en az 1 olmalıdır.";
            }
        };
        _sepetView.RowUpdated += async (_, _) =>
        {
            _sepetView.RefreshData();
            await HesaplaAsync();
        };

        var ozet = new Panel { Dock = DockStyle.Bottom, Height = 330, BackColor = Color.White };
        _lblEczane = Deger(ozet, "Eczane", 14);
        _lblMesafe = Deger(ozet, "Mesafe", 44);
        _lblIlac = Deger(ozet, "İlaç tutarı", 74);
        _lblSgk = Deger(ozet, "SGK indirimi", 104, renk: Renkler.Yesil);
        _lblTeslimat = Deger(ozet, "Teslimat ücreti", 134);
        _lblOdenecek = Deger(ozet, "ÖDENECEK TUTAR", 172, buyuk: true);
        _lblMesaj = Arayuz.Etiket("", 9.5f, false, Renkler.Kirmizi, new Point(16, 214));
        _lblMesaj.AutoSizeMode = LabelAutoSizeMode.None;
        _lblMesaj.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _lblMesaj.Size = new Size(448, 40);
        ozet.Controls.Add(_lblMesaj);
        _btnSiparis = Arayuz.AnaButon("Siparişi Ver", new Point(16, 264), new Size(448, 50), Renkler.Yesil);
        _btnSiparis.Enabled = false;
        _btnSiparis.Click += async (_, _) => await SiparisVerAsync();
        ozet.Controls.Add(_btnSiparis);

        sag.Controls.Add(_sepetGrid);
        sag.Controls.Add(ozet);
        sag.Controls.Add(sepetBaslik);
        sag.Controls.Add(sagUst);

        _sayfaSiparis.Controls.Add(sol);
        _sayfaSiparis.Controls.Add(sag);
        OzetiSifirla(null);
    }

    private void KurListeSayfasi()
    {
        _siparisView = GridKur(_siparisGrid, _siparisler);
        AlanlariEkle(_siparisView, "SiparisNo", "Tarih", "Eczane", "Durum", "Tutar");
        Kolon(_siparisView, "SiparisNo", "Sipariş No", false, 0);
        Kolon(_siparisView, "Tarih", "Tarih", false, 1, "dd.MM.yyyy HH:mm", FormatType.DateTime);
        Kolon(_siparisView, "Eczane", "Eczane", false, 2);
        Kolon(_siparisView, "Durum", "Durum", false, 3);
        Kolon(_siparisView, "Tutar", "Ödenen (TL)", false, 4, "N2");
        _siparisView.OptionsBehavior.Editable = false;
        _siparisView.OptionsFind.AlwaysVisible = true;
        _siparisView.OptionsFind.FindNullPrompt = "Sipariş ara...";
        _sayfaListe.Controls.Add(_siparisGrid);
    }

    private static LabelControl Deger(Panel panel, string baslik, int y, bool buyuk = false, Color? renk = null)
    {
        panel.Controls.Add(Arayuz.Etiket(baslik, buyuk ? 12 : 10, buyuk, buyuk ? Renkler.Lacivert : Renkler.Gri, new Point(16, y)));
        var deger = Arayuz.Etiket("—", buyuk ? 16 : 10.5f, true, renk ?? Renkler.Lacivert, new Point(190, buyuk ? y - 4 : y));
        deger.AutoSizeMode = LabelAutoSizeMode.None;
        deger.Size = new Size(270, 28);
        deger.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
        panel.Controls.Add(deger);
        return deger;
    }

    private static GridView GridKur(GridControl grid, object kaynak)
    {
        var view = new GridView { GridControl = grid };
        grid.MainView = view;
        grid.ViewCollection.Add(view);
        grid.DataSource = kaynak;
        grid.Dock = DockStyle.Fill;
        view.PopulateColumns();
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ColumnAutoWidth = true;
        view.RowHeight = 32;
        return view;
    }

    private static void Kolon(GridView view, string alan, string baslik, bool duzenlenebilir, int sira,
        string? bicim = null, FormatType tur = FormatType.Numeric)
    {
        var kolon = view.Columns.ColumnByFieldName(alan);
        if (kolon == null) return;
        kolon.Caption = baslik;
        kolon.OptionsColumn.AllowEdit = duzenlenebilir;
        kolon.VisibleIndex = sira;
        if (bicim != null)
        {
            kolon.DisplayFormat.FormatType = tur;
            kolon.DisplayFormat.FormatString = bicim;
        }
    }

    /// <summary>Grid boş veriyle kurulduğunda DevExpress kolon üretemez; kolonları açıkça ekler.</summary>
    private static void AlanlariEkle(GridView view, params string[] alanlar)
    {
        foreach (var alan in alanlar)
            if (view.Columns.ColumnByFieldName(alan) == null) view.Columns.AddField(alan);
    }

    private static void Gizle(GridView view, string alan)
    {
        var kolon = view.Columns.ColumnByFieldName(alan);
        if (kolon != null) kolon.Visible = false;
    }

    private static void Genislik(GridView view, string alan, int piksel)
    {
        var kolon = view.Columns.ColumnByFieldName(alan);
        if (kolon != null) kolon.Width = piksel;
    }

    private void SayfaGoster(bool siparis)
    {
        _sayfaSiparis.Visible = siparis;
        _sayfaListe.Visible = !siparis;
        _btnYeni.Appearance.BackColor = siparis ? Renkler.Mavi : Renkler.Gri;
        _btnListe.Appearance.BackColor = siparis ? Renkler.Gri : Renkler.Mavi;
    }

    // ------------------------------------------------------------------ VERİ
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var servis = new VatandasServisi(db);

            foreach (var ilac in await servis.KatalogAsync()) _katalog.Add(ilac);

            var adresler = (await servis.AdresleriAsync(_vatandasId))
                .Select(a => new AdresSecenegi { Id = a.Id, Metin = $"{a.Baslik} - {a.AcikAdres}" })
                .ToList();
            _adres.Properties.DataSource = adresler;
            if (adresler.Count > 0) _adres.EditValue = adresler[0].Id;
        }
        catch (Exception ex)
        {
            Uyari("Veriler yüklenemedi.\n\n" + ex.Message);
        }
    }

    private async Task SiparisleriYukleAsync()
    {
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var liste = await new VatandasServisi(db).SiparislerimAsync(_vatandasId);
            _siparisler.Clear();
            foreach (var s in liste) _siparisler.Add(s);
        }
        catch (Exception ex)
        {
            Uyari("Siparişleriniz yüklenemedi.\n\n" + ex.Message);
        }
    }

    // ------------------------------------------------------------------ SEPET
    private async Task SepeteEkleAsync()
    {
        if (_katalogView.GetFocusedRow() is not KatalogSatiri ilac)
        {
            Uyari("Önce listeden bir ilaç seçiniz.");
            return;
        }

        var mevcut = _sepet.FirstOrDefault(s => s.IlacId == ilac.IlacId);
        if (mevcut != null)
            mevcut.Adet++;
        else
            _sepet.Add(new SepetSatiri { IlacId = ilac.IlacId, IlacAdi = ilac.Ad, BirimFiyat = ilac.Fiyat, Adet = 1 });

        _sepetView.RefreshData();
        await HesaplaAsync();
    }

    private async Task SecileniCikarAsync()
    {
        if (_sepetView.GetFocusedRow() is not SepetSatiri satir)
        {
            Uyari("Önce sepetten bir ilaç seçiniz.");
            return;
        }
        _sepet.Remove(satir);
        await HesaplaAsync();
    }

    private void SepetiTemizle()
    {
        _sepet.Clear();
        _receteId = null;
        _lblReceteDurum.Text = "";
        _hesapSayisi++;
        OzetiSifirla(null);
    }

    private static void Gunluk(string mesaj)
    {
        try
        {
            var yol = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "saglikkapinda-log.txt");
            File.AppendAllText(yol, $"{DateTime.Now:HH:mm:ss} {mesaj}{Environment.NewLine}");
        }
        catch { }
    }

    private async Task FotografdanOkuAsync()
    {
        Gunluk("Fotoğraf okuma başladı, dosya penceresi açılıyor");
        using var dialog = new OpenFileDialog
        {
            Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png",
            Title = "Reçete fotoğrafını seçin"
        };
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
        {
            Gunluk("Dosya seçilmedi, iptal");
            return;
        }
        Gunluk("Dosya seçildi: " + dialog.FileName);

        try
        {
            var bytes = await File.ReadAllBytesAsync(dialog.FileName);
            var mime = Path.GetExtension(dialog.FileName).Equals(".png", StringComparison.OrdinalIgnoreCase)
                ? "image/png" : "image/jpeg";

            using var db = VeritabaniFabrikasi.Olustur();
            Cursor = Cursors.WaitCursor;
            _lblReceteDurum.Appearance.ForeColor = Renkler.Gri;
            _lblReceteDurum.Text = "Fotoğraf okunuyor, lütfen bekleyin...";
            Gunluk("Gemini çağrısı başlıyor, dosya boyutu: " + bytes.Length);
            var okunan = await new FotografOkumaServisi(db).OkuAsync(bytes, mime);
            Gunluk($"Gemini yanıtı alındı, satır sayısı: {okunan.Count}");

            var eslesen = okunan.Where(o => o.Eslesen != null).ToList();
            if (eslesen.Count == 0)
            {
                Uyari("Fotoğrafta katalogdaki ilaçlardan hiçbiri bulunamadı.");
                return;
            }

            _sepet.Clear();
            foreach (var o in eslesen)
            {
                var k = o.Eslesen!;
                _sepet.Add(new SepetSatiri { IlacId = k.IlacId, IlacAdi = k.Ad, BirimFiyat = k.Fiyat, Adet = o.Adet });
            }

            _receteId = null;
            int eksik = okunan.Count - eslesen.Count;
            _lblReceteDurum.Appearance.ForeColor = Renkler.Yesil;
            _lblReceteDurum.Text = $"Fotoğraftan {eslesen.Count} ilaç okundu" +
                (eksik > 0 ? $", {eksik} ilaç eşleşmedi" : "") +
                ". Reçeteli ilaçlar için reçete numarasını girip Reçeteyi Yükle'ye basın.";
            _sepetView.RefreshData();
            Cursor = Cursors.Default;
            Gunluk("Sepet dolduruldu, eşleşen: " + eslesen.Count);
            await HesaplaAsync();
        }
        catch (IsKuraliException ex)
        {
            Cursor = Cursors.Default;
            Gunluk("Kural hatası: " + ex.Message);
            Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            Cursor = Cursors.Default;
            Gunluk("HATA: " + ex);
            Uyari("Fotoğraf okunamadı.\n\n" + ex.Message);
        }
    }

    private async Task ReceteYukleAsync()
    {
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var recete = await new VatandasServisi(db).ReceteGetirAsync(_vatandasId, _txtRecete.Text);

            _sepet.Clear();
            foreach (var k in recete.Kalemler)
                _sepet.Add(new SepetSatiri { IlacId = k.IlacId, IlacAdi = k.IlacAdi, BirimFiyat = k.BirimFiyat, Adet = k.Adet });

            _receteId = recete.ReceteId;
            _lblReceteDurum.Appearance.ForeColor = Renkler.Yesil;
            _lblReceteDurum.Text = $"Reçete {recete.ReceteNo} yüklendi. SGK katkısı uygulanır.";
            await HesaplaAsync();
        }
        catch (IsKuraliException ex)
        {
            _lblReceteDurum.Appearance.ForeColor = Renkler.Kirmizi;
            _lblReceteDurum.Text = ex.Message;
        }
        catch (Exception ex)
        {
            Uyari("Reçete yüklenemedi.\n\n" + ex.Message);
        }
    }

    // ------------------------------------------------------------------ HESAP & SİPARİŞ
    private async Task HesaplaAsync()
    {
        int no = ++_hesapSayisi;

        if (_sepet.Count == 0)
        {
            OzetiSifirla(null);
            return;
        }
        if (_adres.EditValue is not int adresId)
        {
            OzetiSifirla("Teslimat adresi seçiniz.");
            return;
        }

        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var mesafe = new HaversineMesafeHesaplayici();
            var servis = new SiparisOnizlemeServisi(db, new EczaneSecimServisi(db, mesafe), mesafe, new StandartFiyatHesaplayici());
            var istekler = _sepet.Select(s => new SiparisKalemiIstegi(s.IlacId, s.Adet)).ToList();

            var sonuc = await servis.HesaplaAsync(adresId, istekler, _receteId.HasValue);
            if (no != _hesapSayisi) return; // daha yeni bir hesap başladı, bunu yok say

            _son = sonuc;
            OzetiGoster(sonuc);
        }
        catch (Exception ex)
        {
            if (no == _hesapSayisi) OzetiSifirla("Hesaplama yapılamadı: " + ex.Message);
        }
    }

    private void OzetiGoster(SiparisOnizleme o)
    {
        _lblEczane.Text = o.EczaneBulundu ? o.EczaneAdi : "—";
        _lblMesafe.Text = o.EczaneBulundu ? $"{o.MesafeKm:N1} km" : "—";
        _lblIlac.Text = $"{o.IlacTutari:N2} TL";
        _lblSgk.Text = o.SgkIndirimi > 0 ? $"- {o.SgkIndirimi:N2} TL" : "0,00 TL";
        _lblTeslimat.Text = o.EczaneBulundu ? $"{o.TeslimatUcreti:N2} TL" : "—";
        _lblOdenecek.Text = o.EczaneBulundu ? $"{o.OdenecekTutar:N2} TL" : "—";
        _lblMesaj.Text = o.Mesaj ?? "";
        _btnSiparis.Enabled = o.EczaneBulundu && string.IsNullOrEmpty(o.Mesaj);
    }

    private void OzetiSifirla(string? mesaj)
    {
        _son = null;
        _lblEczane.Text = _lblMesafe.Text = _lblIlac.Text = _lblSgk.Text = _lblTeslimat.Text = _lblOdenecek.Text = "—";
        _lblMesaj.Text = mesaj ?? "";
        _btnSiparis.Enabled = false;
    }

    private async Task SiparisVerAsync()
    {
        if (_son is not { EczaneBulundu: true } son || _adres.EditValue is not int adresId || _sepet.Count == 0)
            return;

        var cevap = XtraMessageBox.Show(
            $"{son.EczaneAdi} eczanesinden {son.OdenecekTutar:N2} TL tutarında sipariş verilsin mi?",
            "Sipariş Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        _btnSiparis.Enabled = false;
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var mesafe = new HaversineMesafeHesaplayici();
            var servis = new SiparisServisi(db, new EczaneSecimServisi(db, mesafe), mesafe, new StandartFiyatHesaplayici());
            var istekler = _sepet.Select(s => new SiparisKalemiIstegi(s.IlacId, s.Adet)).ToList();

            var siparis = await servis.SiparisOlusturAsync(_vatandasId, adresId, istekler, _receteId);

            XtraMessageBox.Show(
                $"Siparişiniz alındı!\n\nSipariş No: {siparis.SiparisNo}\nEczane: {son.EczaneAdi}\nÖdenecek tutar: {siparis.OdenecekTutar:N2} TL",
                "SağlıkKapında", MessageBoxButtons.OK, MessageBoxIcon.Information);

            SepetiTemizle();
        }
        catch (IsKuraliException ex)
        {
            Uyari(ex.Message);
            await HesaplaAsync();
        }
        catch (Exception ex)
        {
            Uyari("Sipariş verilemedi.\n\n" + ex.Message);
            await HesaplaAsync();
        }
    }

    private static void Uyari(string mesaj) =>
        XtraMessageBox.Show(mesaj, "SağlıkKapında", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
