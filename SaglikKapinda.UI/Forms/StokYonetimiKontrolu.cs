using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Business.Services;

namespace SaglikKapinda.UI.Forms;

/// <summary>Eczane paneli ana ekranı: stok listesi (GridControl), ekle / güncelle / sil.</summary>
public class StokYonetimiKontrolu : XtraUserControl
{
    private readonly int _eczaneId;
    private readonly GridControl _grid = new();
    private readonly GridView _view;
    private readonly BindingList<StokSatiri> _veri = new();
    private readonly LabelControl _lblCesit;
    private readonly LabelControl _lblAdet;
    private readonly LabelControl _lblKritik;
    private bool _yukleniyor;

    public StokYonetimiKontrolu(int eczaneId, string eczaneAdi)
    {
        _eczaneId = eczaneId;
        BackColor = Renkler.AcikGri;
        Padding = new Padding(28, 22, 28, 22);

        // ---- Üst başlık + özet kartları ----
        var ust = new Panel { Dock = DockStyle.Top, Height = 150, BackColor = Renkler.AcikGri };
        ust.Controls.Add(Arayuz.Etiket("Stok Yönetimi", 20, true, Renkler.Lacivert, new Point(0, 0)));
        ust.Controls.Add(Arayuz.Etiket(eczaneAdi, 11, false, Renkler.Gri, new Point(2, 40)));
        _lblCesit = Kart(ust, "Toplam ilaç çeşidi", Renkler.Mavi, new Point(0, 70));
        _lblAdet = Kart(ust, "Toplam stok adedi", Renkler.Yesil, new Point(260, 70));
        _lblKritik = Kart(ust, "Kritik stoktaki ilaç", Renkler.Kirmizi, new Point(520, 70));

        // ---- Araç çubuğu ----
        var arac = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Renkler.AcikGri };
        var btnEkle = Arayuz.AnaButon("+  İlaç Ekle", new Point(0, 8), new Size(150, 40));
        btnEkle.Click += async (_, _) => await IlacEkleAsync();
        var btnSil = Arayuz.AnaButon("Stoktan Kaldır", new Point(162, 8), new Size(160, 40), Renkler.Kirmizi);
        btnSil.Click += async (_, _) => await SecileniSilAsync();
        var btnYenile = Arayuz.AnaButon("Yenile", new Point(334, 8), new Size(110, 40), Renkler.Gri);
        btnYenile.Click += async (_, _) => await YenileAsync();
        arac.Controls.AddRange(new Control[] { btnEkle, btnSil, btnYenile });

        // ---- Grid ----
        _view = new GridView { GridControl = _grid };
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        _grid.DataSource = _veri;
        _grid.Dock = DockStyle.Fill;
        GridiAyarla();

        Controls.Add(_grid);
        Controls.Add(arac);
        Controls.Add(ust);
    }

    private static LabelControl Kart(Panel ust, string baslik, Color vurgu, Point konum)
    {
        var kart = new Panel { Location = konum, Size = new Size(240, 74), BackColor = Color.White };
        kart.Controls.Add(Arayuz.Etiket(baslik, 9.5f, false, Renkler.Gri, new Point(16, 10)));
        var deger = Arayuz.Etiket("0", 20, true, vurgu, new Point(16, 32));
        kart.Controls.Add(deger);
        ust.Controls.Add(kart);
        return deger;
    }

    private void GridiAyarla()
    {
        _view.PopulateColumns();

        int sira = 0;
        void Kolon(string alan, string baslik, bool duzenlenebilir, string? bicim = null)
        {
            var kolon = _view.Columns.ColumnByFieldName(alan);
            if (kolon == null) return;
            kolon.Caption = baslik;
            kolon.OptionsColumn.AllowEdit = duzenlenebilir;
            kolon.VisibleIndex = sira++;
            if (bicim != null)
            {
                kolon.DisplayFormat.FormatType = FormatType.Numeric;
                kolon.DisplayFormat.FormatString = bicim;
            }
        }

        Kolon("IlacAdi", "İlaç", false);
        Kolon("Barkod", "Barkod", false);
        Kolon("ListeFiyati", "Fiyat (TL)", false, "N2");
        Kolon("SgkOrani", "SGK Oranı", false, "P0");
        Kolon("Adet", "Adet", true);
        Kolon("KritikSeviye", "Kritik Seviye", true);
        Kolon("Durum", "Durum", false);

        var gizli1 = _view.Columns.ColumnByFieldName("IlacId");
        if (gizli1 != null) gizli1.Visible = false;
        var gizli2 = _view.Columns.ColumnByFieldName("KritikMi");
        if (gizli2 != null) gizli2.Visible = false;

        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ColumnAutoWidth = true;
        _view.OptionsFind.AlwaysVisible = true;
        _view.OptionsBehavior.Editable = true;
        _view.RowHeight = 34;

        _view.RowStyle += (_, e) =>
        {
            if (e.RowHandle >= 0 && _view.GetRow(e.RowHandle) is StokSatiri satir && satir.KritikMi)
            {
                e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
                e.Appearance.ForeColor = Color.FromArgb(153, 27, 27);
                e.HighPriority = true;
            }
        };

        _view.ValidateRow += (_, e) =>
        {
            if (e.Row is StokSatiri satir && (satir.Adet < 0 || satir.KritikSeviye < 0))
            {
                e.Valid = false;
                e.ErrorText = "Adet ve kritik seviye negatif olamaz.";
            }
        };

        _view.RowUpdated += async (_, e) => await SatiriKaydetAsync(e.Row as StokSatiri);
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
            var liste = await new StokServisi(db).ListeleAsync(_eczaneId);

            _yukleniyor = true;
            _veri.Clear();
            foreach (var satir in liste) _veri.Add(satir);
            _yukleniyor = false;

            OzetiGuncelle();
        }
        catch (Exception ex)
        {
            _yukleniyor = false;
            Hata("Stok listesi yüklenemedi.\n\n" + ex.Message);
        }
    }

    private void OzetiGuncelle()
    {
        _lblCesit.Text = _veri.Count.ToString();
        _lblAdet.Text = _veri.Sum(s => s.Adet).ToString("N0");
        _lblKritik.Text = _veri.Count(s => s.KritikMi).ToString();
    }

    private async Task SatiriKaydetAsync(StokSatiri? satir)
    {
        if (satir == null || _yukleniyor) return;
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            await new StokServisi(db).StokGuncelleAsync(_eczaneId, satir.IlacId, satir.Adet, satir.KritikSeviye);
            OzetiGuncelle();
            _view.RefreshData();
        }
        catch (IsKuraliException ex)
        {
            Hata(ex.Message);
            await YenileAsync();
        }
        catch (Exception ex)
        {
            Hata("Stok güncellenemedi.\n\n" + ex.Message);
            await YenileAsync();
        }
    }

    private async Task IlacEkleAsync()
    {
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var servis = new StokServisi(db);
            var ilaclar = await servis.StogaEklenebilirIlaclarAsync(_eczaneId);
            if (ilaclar.Count == 0)
            {
                XtraMessageBox.Show("Katalogdaki tüm ilaçlar zaten stoğunuzda.", "SağlıkKapında",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new StokEkleFormu(ilaclar);
            if (form.ShowDialog(FindForm()) != DialogResult.OK) return;

            await servis.StogaEkleAsync(_eczaneId, form.SecilenIlacId, form.Adet, form.KritikSeviye);
            await YenileAsync();
        }
        catch (IsKuraliException ex)
        {
            Hata(ex.Message);
        }
        catch (Exception ex)
        {
            Hata("İlaç eklenemedi.\n\n" + ex.Message);
        }
    }

    private async Task SecileniSilAsync()
    {
        if (_view.GetFocusedRow() is not StokSatiri satir)
        {
            XtraMessageBox.Show("Önce listeden bir ilaç seçiniz.", "SağlıkKapında",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var cevap = XtraMessageBox.Show($"{satir.IlacAdi} stoğunuzdan kaldırılsın mı?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            await new StokServisi(db).StokSilAsync(_eczaneId, satir.IlacId);
            await YenileAsync();
        }
        catch (IsKuraliException ex)
        {
            Hata(ex.Message);
        }
        catch (Exception ex)
        {
            Hata("İlaç kaldırılamadı.\n\n" + ex.Message);
        }
    }

    private static void Hata(string mesaj) =>
        XtraMessageBox.Show(mesaj, "SağlıkKapında", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
