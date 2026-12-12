using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SaglikKapinda.Business;
using SaglikKapinda.Business.Models;
using SaglikKapinda.Business.Services;
using SaglikKapinda.Data;
using SaglikKapinda.Entities;
using SaglikKapinda.UI.Tasarim;

namespace SaglikKapinda.UI.Forms;

/// <summary>Yönetici sayfası: eczacı/kurye için tek kullanımlık davet kodu üretir ve kodların durumunu listeler.</summary>
public class DavetYonetimKontrolu : XtraUserControl
{
    private readonly int _yoneticiId;
    private readonly ComboBoxEdit _cmbRol = new();
    private readonly ComboBoxEdit _cmbEczane = new();
    private readonly LabelControl _lblSonuc;
    private readonly GridControl _grid = new();
    private readonly GridView _view;
    private readonly BindingList<DavetSatiri> _veri = new();

    public DavetYonetimKontrolu(int yoneticiId)
    {
        _yoneticiId = yoneticiId;
        BackColor = Renkler.AcikGri;

        // ---------- Üst bölüm: rol, eczane, düğme ----------
        var ust = new Panel { Dock = DockStyle.Top, Height = 170, BackColor = Renkler.AcikGri };
        ust.Controls.Add(Arayuz.Etiket("Hesap Davetleri", 20, true, Renkler.Lacivert, new Point(28, 14)));
        ust.Controls.Add(Arayuz.Etiket(
            "Eczacı ve kurye hesapları yalnızca davet kodu ile açılır. Kodu ilgili kişiye iletin; kod bir kez kullanılabilir.",
            9.5f, false, Renkler.Gri, new Point(30, 52)));

        ust.Controls.Add(Arayuz.Etiket("Rol", 10, true, Renkler.Lacivert, new Point(30, 84)));
        _cmbRol.Location = new Point(30, 106);
        _cmbRol.Size = new Size(190, 28);
        _cmbRol.Properties.Items.AddRange(new object[] { "Eczacı", "Kurye" });
        _cmbRol.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbRol.SelectedIndex = 0;
        _cmbRol.SelectedIndexChanged += (_, _) => _cmbEczane.Enabled = _cmbRol.SelectedIndex == 0;
        ust.Controls.Add(_cmbRol);

        ust.Controls.Add(Arayuz.Etiket("Eczane (eczacı için)", 10, true, Renkler.Lacivert, new Point(240, 84)));
        _cmbEczane.Location = new Point(240, 106);
        _cmbEczane.Size = new Size(330, 28);
        _cmbEczane.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        ust.Controls.Add(_cmbEczane);

        var btnUret = Arayuz.AnaButon("Kod Üret", new Point(590, 104), new Size(150, 34), Renkler.Yesil);
        btnUret.Click += async (_, _) => await KodUretAsync();
        ust.Controls.Add(btnUret);

        _lblSonuc = Arayuz.Etiket("", 14, true, Renkler.Yesil, new Point(30, 140));
        _lblSonuc.AutoSizeMode = LabelAutoSizeMode.None;
        _lblSonuc.Size = new Size(700, 26);
        ust.Controls.Add(_lblSonuc);

        // ---------- Alt bölüm: davet listesi ----------
        var alt = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 0, 28, 22), BackColor = Renkler.AcikGri };
        _grid.Dock = DockStyle.Fill;
        alt.Controls.Add(_grid);
        _view = GridYardimcisi.Kur(_grid, _veri);

        Controls.Add(alt);
        Controls.Add(ust);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var eczaneler = await new YoneticiServisi(db).EczanelerAsync();
            _cmbEczane.Properties.Items.Clear();
            foreach (var e2 in eczaneler) _cmbEczane.Properties.Items.Add(new EczaneSecenegi(e2.Id, e2.Ad));
            if (_cmbEczane.Properties.Items.Count > 0) _cmbEczane.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            Uyari("Eczaneler yüklenemedi.\n\n" + ex.Message);
        }
        await YenileAsync();
    }

    private async Task KodUretAsync()
    {
        _lblSonuc.Appearance.ForeColor = Renkler.Kirmizi;
        _lblSonuc.Text = "";

        var rol = _cmbRol.SelectedIndex == 0 ? Rol.Eczaci : Rol.Kurye;
        int? eczaneId = null;
        if (rol == Rol.Eczaci)
        {
            if (_cmbEczane.SelectedItem is not EczaneSecenegi secili)
            {
                _lblSonuc.Text = "Eczacı kodu için bir eczane seçin.";
                return;
            }
            eczaneId = secili.Id;
        }

        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var davet = await new DavetServisi(db).KodUretAsync(rol, eczaneId, _yoneticiId);
            _lblSonuc.Appearance.ForeColor = Renkler.Yesil;
            _lblSonuc.Text = $"Yeni davet kodu: {davet.Kod}";
            await YenileAsync();
        }
        catch (IsKuraliException ex)
        {
            _lblSonuc.Text = ex.Message;
        }
        catch (Exception)
        {
            _lblSonuc.Text = "Kod üretilemedi. Veritabanı çalışıyor mu?";
        }
    }

    private async Task YenileAsync()
    {
        try
        {
            using var db = VeritabaniFabrikasi.Olustur();
            var liste = await new DavetServisi(db).ListeleAsync();
            _veri.Clear();
            foreach (var satir in liste) _veri.Add(satir);
        }
        catch (Exception ex)
        {
            Uyari("Davet kodları yüklenemedi.\n\n" + ex.Message);
        }
    }

    private static void Uyari(string mesaj) =>
        XtraMessageBox.Show(mesaj, "SağlıkKapında", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}

/// <summary>Eczane açılır listesinde gösterilen ve seçildiğinde Id'sini taşıyan öğe.</summary>
public record EczaneSecenegi(int Id, string Ad)
{
    public override string ToString() => Ad;
}
