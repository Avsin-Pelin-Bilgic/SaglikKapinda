using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Business.Services;

namespace SaglikKapinda.UI.Forms;

/// <summary>Kurye paneli: kendisine atanan teslimatlar ve "Teslim Edildi" işlemi. Her 15 sn'de otomatik yenilenir.</summary>
public class KuryeTeslimatKontrolu : XtraUserControl
{
    private readonly int _kuryeId;
    private readonly GridControl _grid = new();
    private readonly GridView _view;
    private readonly BindingList<KuryeTeslimatSatiri> _veri = new();
    private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 15000 };
    private readonly LabelControl _lblOzet;
    private bool _yenileniyor;

    public KuryeTeslimatKontrolu(int kuryeId)
    {
        _kuryeId = kuryeId;
        BackColor = Renkler.AcikGri;
        Padding = new Padding(28, 22, 28, 22);

        var ust = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Renkler.AcikGri };
        ust.Controls.Add(Arayuz.Etiket("Teslimatlarım", 20, true, Renkler.Lacivert, new Point(0, 0)));
        _lblOzet = Arayuz.Etiket("", 11, false, Renkler.Gri, new Point(2, 42));
        ust.Controls.Add(_lblOzet);

        var arac = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Renkler.AcikGri };
        var btnTeslim = Arayuz.AnaButon("Teslim Edildi", new Point(0, 8), new Size(170, 40), Renkler.Yesil);
        btnTeslim.Click += async (_, _) => await TeslimEtAsync();
        var btnYenile = Arayuz.AnaButon("Yenile", new Point(182, 8), new Size(100, 40), Renkler.Gri);
        btnYenile.Click += async (_, _) => await YenileAsync(false);
        arac.Controls.AddRange(new Control[] { btnTeslim, btnYenile });

        _view = GridYardimcisi.Kur(_grid, _veri);
        GridYardimcisi.Kolon(_view, "SiparisNo", "Sipariş No", 0, 150);
        GridYardimcisi.Kolon(_view, "Zaman", "Zaman", 1, 120, "dd.MM HH:mm", DevExpress.Utils.FormatType.DateTime);
        GridYardimcisi.Kolon(_view, "Eczane", "Alınacak Eczane", 2, 160);
        GridYardimcisi.Kolon(_view, "Hasta", "Teslim Edilecek", 3, 150);
        GridYardimcisi.Kolon(_view, "Adres", "Adres", 4, 280);
        GridYardimcisi.Kolon(_view, "Durum", "Durum", 5, 130);
        GridYardimcisi.Gizle(_view, "SiparisId", "DurumKodu");

        _view.RowStyle += (_, e) =>
        {
            if (e.RowHandle >= 0 && _view.GetRow(e.RowHandle) is KuryeTeslimatSatiri satir
                && GridYardimcisi.DurumRengi(satir.DurumKodu) is { } renk)
            {
                e.Appearance.BackColor = renk;
                e.HighPriority = true;
            }
        };

        Controls.Add(_grid);
        Controls.Add(arac);
        Controls.Add(ust);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await YenileAsync(false);
        _zamanlayici.Tick += async (_, _) => await YenileAsync(true);
        _zamanlayici.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _zamanlayici.Dispose();
        base.Dispose(disposing);
    }

    private async Task YenileAsync(bool sessiz)
    {
        if (_yenileniyor) return;
        _yenileniyor = true;
        try
        {
            int? odak = (_view.GetFocusedRow() as KuryeTeslimatSatiri)?.SiparisId;

            using var db = VeritabaniFabrikasi.Olustur();
            var liste = await new SiparisYonetimServisi(db, new HaversineMesafeHesaplayici()).KuryeTeslimatlariAsync(_kuryeId);

            _veri.Clear();
            foreach (var s in liste) _veri.Add(s);

            if (odak != null)
            {
                int satir = _view.LocateByValue("SiparisId", odak.Value);
                if (satir != GridControl.InvalidRowHandle) _view.FocusedRowHandle = satir;
            }

            int aktif = liste.Count(s => s.DurumKodu is SaglikKapinda.Entities.SiparisDurumu.Alindi
                or SaglikKapinda.Entities.SiparisDurumu.Hazirlaniyor
                or SaglikKapinda.Entities.SiparisDurumu.Yolda);
            int tamam = liste.Count(s => s.DurumKodu == SaglikKapinda.Entities.SiparisDurumu.TeslimEdildi);
            _lblOzet.Text = $"{aktif} aktif teslimat  ·  {tamam} tamamlanan";
        }
        catch (Exception ex)
        {
            if (!sessiz) Uyari("Teslimatlar yüklenemedi.\n\n" + ex.Message);
        }
        finally
        {
            _yenileniyor = false;
        }
    }

    private async Task TeslimEtAsync()
    {
        if (_view.GetFocusedRow() is not KuryeTeslimatSatiri satir)
        {
            Uyari("Önce listeden bir teslimat seçiniz.");
            return;
        }
        if (XtraMessageBox.Show($"{satir.SiparisNo} numaralı sipariş teslim edildi olarak işaretlensin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            await new SiparisYonetimServisi(db, new HaversineMesafeHesaplayici()).TeslimEtAsync(_kuryeId, satir.SiparisId);
        }
        catch (IsKuraliException ex)
        {
            Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            Uyari("İşlem yapılamadı.\n\n" + ex.Message);
        }
        await YenileAsync(false);
    }

    private static void Uyari(string mesaj) =>
        XtraMessageBox.Show(mesaj, "SağlıkKapında", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
