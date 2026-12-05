using DevExpress.XtraEditors;

namespace SaglikKapinda.UI.Forms;

/// <summary>Eczane paneli ana alanı: "Gelen Siparişler" ve "Stok Yönetimi" arasında geçiş.</summary>
public class EczaneAnaKontrolu : XtraUserControl
{
    private readonly Control _siparisler;
    private readonly Control _stok;
    private readonly SimpleButton _btnSiparis;
    private readonly SimpleButton _btnStok;

    public EczaneAnaKontrolu(int eczaneId, string eczaneAdi)
    {
        BackColor = Renkler.AcikGri;

        var nav = new Panel { Dock = DockStyle.Top, Height = 66, BackColor = Renkler.AcikGri };
        _btnSiparis = Arayuz.AnaButon("Gelen Siparişler", new Point(28, 16), new Size(180, 38));
        _btnStok = Arayuz.AnaButon("Stok Yönetimi", new Point(220, 16), new Size(180, 38), Renkler.Gri);
        _btnSiparis.Click += (_, _) => Goster(true);
        _btnStok.Click += (_, _) => Goster(false);
        nav.Controls.AddRange(new Control[] { _btnSiparis, _btnStok });

        _siparisler = new EczaneSiparisKontrolu(eczaneId) { Dock = DockStyle.Fill };
        _stok = new StokYonetimiKontrolu(eczaneId, eczaneAdi) { Dock = DockStyle.Fill, Visible = false };

        Controls.Add(_stok);
        Controls.Add(_siparisler);
        Controls.Add(nav);
    }

    private void Goster(bool siparisler)
    {
        _siparisler.Visible = siparisler;
        _stok.Visible = !siparisler;
        _btnSiparis.Appearance.BackColor = siparisler ? Renkler.Mavi : Renkler.Gri;
        _btnStok.Appearance.BackColor = siparisler ? Renkler.Gri : Renkler.Mavi;
    }
}
