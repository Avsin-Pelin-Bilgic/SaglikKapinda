using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using SaglikKapinda.Entities;
using SaglikKapinda.UI.Tasarim;

namespace SaglikKapinda.UI.Forms;

/// <summary>Yan menüdeki bir sayfa: başlık, simge ve sayfayı üreten işlev (ilk tıklamada oluşturulur).</summary>
public record SayfaTanimi(string Metin, string Ikon, Func<Control> Olustur);

/// <summary>
/// Tüm rol panellerinin ortak kabuğu (kalıtım): sol menü, üst başlık çubuğu, PDF dışa aktarma ve içerik alanı.
/// Alt sınıflar yalnızca hangi sayfaları göstereceğini bildirir.
/// </summary>
public abstract class PanelFormuTabani : XtraForm
{
    protected Kullanici Kullanici { get; }
    protected abstract string PanelAdi { get; }
    protected abstract IReadOnlyList<SayfaTanimi> Sayfalar();

    private readonly List<MenuOgesi> _menu = new();
    private readonly Dictionary<int, Control> _sayfalar = new();
    private readonly Panel _icerik = new() { Dock = DockStyle.Fill, BackColor = Renkler.AcikGri };
    private readonly Label _baslik = new();
    private readonly SimpleButton _pdfDugme = new();
    private IReadOnlyList<SayfaTanimi> _tanimlar = Array.Empty<SayfaTanimi>();

    protected PanelFormuTabani(Kullanici kullanici)
    {
        Kullanici = kullanici;
        ClientSize = new Size(1366, 780);
        StartPosition = FormStartPosition.CenterScreen;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Text = $"SağlıkKapında - {PanelAdi}";
        _tanimlar = Sayfalar();

        // ---------- Sol menü (beyaz) ----------
        var yan = new Panel { Dock = DockStyle.Left, Width = 250, BackColor = Color.White };

        var sinir = new Panel { Dock = DockStyle.Right, Width = 1, BackColor = Color.FromArgb(0xE1, 0xE8, 0xE9) };
        yan.Controls.Add(sinir);

        var logo = new Panel { Dock = DockStyle.Top, Height = 112, BackColor = Color.White };
        logo.Controls.Add(Arayuz.Etiket("SağlıkKapında", 17, true, Renkler.Lacivert, new Point(26, 30)));
        logo.Controls.Add(Arayuz.Etiket("Her zaman, her yerde sağlık", 9, false, Renkler.Gri, new Point(28, 66)));

        var menuAlani = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        for (int i = 0; i < _tanimlar.Count; i++)
        {
            int sira = i;
            var ogesi = new MenuOgesi
            {
                Ikon = _tanimlar[i].Ikon,
                Metin = _tanimlar[i].Metin,
                Location = new Point(0, 8 + i * 52),
                Size = new Size(249, 48),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            ogesi.Click += (_, _) => SayfaGoster(sira);
            _menu.Add(ogesi);
            menuAlani.Controls.Add(ogesi);
        }

        var cikis = new MenuOgesi { Ikon = Simgeler.Cikis, Metin = "Çıkış Yap", Dock = DockStyle.Bottom, Height = 56 };
        cikis.Click += (_, _) =>
        {
            Oturum.Aktif = null;
            Oturum.YenidenGiris = true;
            Close();
        };

        yan.Controls.Add(menuAlani);
        yan.Controls.Add(cikis);
        yan.Controls.Add(logo);

        // ---------- Sağ taraf: üst çubuk + içerik ----------
        var ustCubuk = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
        _baslik.AutoSize = true;
        _baslik.Font = new Font("Segoe UI", 17, FontStyle.Bold);
        _baslik.ForeColor = Renkler.Lacivert;
        _baslik.Location = new Point(28, 8);
        ustCubuk.Controls.Add(_baslik);

        var altBaslik = new Label
        {
            AutoSize = true,
            Text = PanelAdi,
            Font = new Font("Segoe UI", 9),
            ForeColor = Renkler.Gri,
            Location = new Point(30, 44)
        };
        ustCubuk.Controls.Add(altBaslik);

        // PDF dışa aktarma düğmesi (aktif sayfadaki tabloyu PDF'e çevirir)
        _pdfDugme.Text = "PDF'e Aktar";
        _pdfDugme.Size = new Size(130, 36);
        _pdfDugme.Location = new Point(ustCubuk.Width - 560, 18);
        _pdfDugme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _pdfDugme.Appearance.BackColor = Renkler.Mavi;
        _pdfDugme.Appearance.ForeColor = Color.White;
        _pdfDugme.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _pdfDugme.Appearance.Options.UseBackColor = true;
        _pdfDugme.Appearance.Options.UseForeColor = true;
        _pdfDugme.Appearance.Options.UseFont = true;
        _pdfDugme.Click += (_, _) => PdfAktar();
        ustCubuk.Controls.Add(_pdfDugme);

        var avatar = new Avatar { Harf = Kullanici.Ad.Length > 0 ? Kullanici.Ad[..1].ToUpperInvariant() : "?" };
        var adEtiketi = new Label
        {
            AutoSize = true,
            Text = Kullanici.TamAd,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Renkler.Lacivert
        };
        ustCubuk.Controls.Add(avatar);
        ustCubuk.Controls.Add(adEtiketi);

        void Konumla()
        {
            avatar.Location = new Point(ustCubuk.Width - avatar.Width - 28, 15);
            adEtiketi.Location = new Point(avatar.Left - adEtiketi.PreferredWidth - 12, 26);
            _pdfDugme.Location = new Point(adEtiketi.Left - _pdfDugme.Width - 24, 18);
        }
        ustCubuk.Resize += (_, _) => Konumla();
        Konumla();

        var ayirac = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(0xE2, 0xE8, 0xF0) };
        ustCubuk.Controls.Add(ayirac);

        var sag = new Panel { Dock = DockStyle.Fill, BackColor = Renkler.AcikGri };
        sag.Controls.Add(_icerik);
        sag.Controls.Add(ustCubuk);

        Controls.Add(sag);
        Controls.Add(yan);

        if (_tanimlar.Count > 0) SayfaGoster(0);

        // Sağ altta sohbet asistanı (tüm rol panellerinde ortak)
        AsistanBalonu.Ekle(this, PanelAdi);
    }

    private void SayfaGoster(int sira)
    {
        for (int i = 0; i < _menu.Count; i++) _menu[i].Secili = i == sira;
        _baslik.Text = _tanimlar[sira].Metin;

        if (!_sayfalar.TryGetValue(sira, out var sayfa))
        {
            sayfa = _tanimlar[sira].Olustur();
            sayfa.Dock = DockStyle.Fill;
            _sayfalar[sira] = sayfa;
            _icerik.Controls.Add(sayfa);
        }

        foreach (Control c in _icerik.Controls) c.Visible = ReferenceEquals(c, sayfa);
        sayfa.BringToFront();
    }

    /// <summary>Aktif sayfadaki ilk görünür tabloyu (GridControl) PDF dosyasına aktarır.</summary>
    private void PdfAktar()
    {
        var grid = GorunurGridBul(_icerik);
        if (grid == null)
        {
            XtraMessageBox.Show("Bu sayfada PDF'e aktarılacak bir tablo yok.", "SağlıkKapında",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var kayit = new SaveFileDialog
        {
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = $"{_baslik.Text}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
        };
        if (kayit.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            grid.ExportToPdf(kayit.FileName);
            XtraMessageBox.Show("PDF kaydedildi:\n" + kayit.FileName, "SağlıkKapında",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("PDF oluşturulamadı.\n\n" + ex.Message, "SağlıkKapında",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static GridControl? GorunurGridBul(Control kok)
    {
        foreach (Control c in kok.Controls)
        {
            if (!c.Visible) continue;
            if (c is GridControl g) return g;
            var alt = GorunurGridBul(c);
            if (alt != null) return alt;
        }
        return null;
    }
}
