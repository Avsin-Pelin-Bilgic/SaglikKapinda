using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Business.Services;

namespace SaglikKapinda.UI.Forms;

/// <summary>Eczane paneli: gelen siparişler, hazırlama, kuryeye verme, iptal. Her 15 sn'de otomatik yenilenir.</summary>
public class EczaneSiparisKontrolu : XtraUserControl
{
    private readonly int _eczaneId;
    private readonly GridControl _grid = new();
    private readonly GridView _view;
    private readonly BindingList<EczaneSiparisSatiri> _veri = new();
    private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 15000 };
    private readonly LabelControl _lblOzet;
    private bool _yenileniyor;

    public EczaneSiparisKontrolu(int eczaneId)
    {
        _eczaneId = eczaneId;
        BackColor = Renkler.AcikGri;
        Padding = new Padding(28, 22, 28, 22);

        var ust = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Renkler.AcikGri };
        ust.Controls.Add(Arayuz.Etiket("Gelen Siparişler", 20, true, Renkler.Lacivert, new Point(0, 0)));
        _lblOzet = Arayuz.Etiket("", 11, false, Renkler.Gri, new Point(2, 42));
        ust.Controls.Add(_lblOzet);

        var arac = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Renkler.AcikGri };
        var btnHazirla = Arayuz.AnaButon("Hazırlamaya Başla", new Point(0, 8), new Size(190, 40));
        btnHazirla.Click += async (_, _) => await IslemYapAsync((s, id) => s.HazirlamayaBaslaAsync(_eczaneId, id));
        var btnKurye = Arayuz.AnaButon("Kuryeye Ver", new Point(202, 8), new Size(150, 40), Renkler.Yesil);
        btnKurye.Click += async (_, _) => await IslemYapAsync((s, id) => s.KuryeyeVerAsync(_eczaneId, id));
        var btnIptal = Arayuz.AnaButon("İptal Et", new Point(364, 8), new Size(130, 40), Renkler.Kirmizi);
        btnIptal.Click += async (_, _) => await IslemYapAsync(
            (s, id) => s.IptalEtAsync(_eczaneId, id),
            "Bu sipariş iptal edilsin mi? İlaçlar stoğunuza geri eklenir.");
        var btnYenile = Arayuz.AnaButon("Yenile", new Point(506, 8), new Size(100, 40), Renkler.Gri);
        btnYenile.Click += async (_, _) => await YenileAsync(false);
        arac.Controls.AddRange(new Control[] { btnHazirla, btnKurye, btnIptal, btnYenile });

        _view = GridYardimcisi.Kur(_grid, _veri);
        GridYardimcisi.Kolon(_view, "SiparisNo", "Sipariş No", 0, 150);
        GridYardimcisi.Kolon(_view, "Zaman", "Zaman", 1, 120, "dd.MM HH:mm", DevExpress.Utils.FormatType.DateTime);
        GridYardimcisi.Kolon(_view, "Hasta", "Hasta", 2, 150);
        GridYardimcisi.Kolon(_view, "Ilaclar", "İlaçlar", 3, 320);
        GridYardimcisi.Kolon(_view, "Tutar", "Tutar (TL)", 4, 100, "N2");
        GridYardimcisi.Kolon(_view, "Kurye", "Kurye", 5, 130);
        GridYardimcisi.Kolon(_view, "Durum", "Durum", 6, 130);
        GridYardimcisi.Gizle(_view, "SiparisId", "DurumKodu");

        _view.RowStyle += (_, e) =>
        {
            if (e.RowHandle >= 0 && _view.GetRow(e.RowHandle) is EczaneSiparisSatiri satir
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
            int? odak = (_view.GetFocusedRow() as EczaneSiparisSatiri)?.SiparisId;

            using var db = VeritabaniFabrikasi.Olustur();
            var liste = await new SiparisYonetimServisi(db, new HaversineMesafeHesaplayici()).EczaneSiparisleriAsync(_eczaneId);

            _veri.Clear();
            foreach (var s in liste) _veri.Add(s);

            if (odak != null)
            {
                int satir = _view.LocateByValue("SiparisId", odak.Value);
                if (satir != GridControl.InvalidRowHandle) _view.FocusedRowHandle = satir;
            }

            int yeni = liste.Count(s => s.DurumKodu == SaglikKapinda.Entities.SiparisDurumu.Alindi);
            int hazirlaniyor = liste.Count(s => s.DurumKodu == SaglikKapinda.Entities.SiparisDurumu.Hazirlaniyor);
            int yolda = liste.Count(s => s.DurumKodu == SaglikKapinda.Entities.SiparisDurumu.Yolda);
            _lblOzet.Text = $"{yeni} yeni  ·  {hazirlaniyor} hazırlanıyor  ·  {yolda} yolda";
        }
        catch (Exception ex)
        {
            if (!sessiz) Uyari("Siparişler yüklenemedi.\n\n" + ex.Message);
        }
        finally
        {
            _yenileniyor = false;
        }
    }

    private async Task IslemYapAsync(Func<SiparisYonetimServisi, int, Task> islem, string? onayMetni = null)
    {
        if (_view.GetFocusedRow() is not EczaneSiparisSatiri satir)
        {
            Uyari("Önce listeden bir sipariş seçiniz.");
            return;
        }
        if (onayMetni != null &&
            XtraMessageBox.Show(onayMetni, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            await islem(new SiparisYonetimServisi(db, new HaversineMesafeHesaplayici()), satir.SiparisId);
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
