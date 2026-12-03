using DevExpress.XtraEditors;
using SaglikKapinda.Entities;

namespace SaglikKapinda.UI.Forms;

/// <summary>Tüm rol panellerinin ortak iskeleti (kalıtım): yan menü + içerik alanı + çıkış.</summary>
public abstract class PanelFormuTabani : XtraForm
{
    protected Kullanici Kullanici { get; }
    protected abstract string PanelAdi { get; }

    /// <summary>Alt sınıflar kendi ana ekranlarını buradan verir; vermezse geçici karşılama yazısı gösterilir.</summary>
    protected virtual Control? IcerikOlustur() => null;

    protected PanelFormuTabani(Kullanici kullanici)
    {
        Kullanici = kullanici;
        ClientSize = new Size(1280, 760);
        StartPosition = FormStartPosition.CenterScreen;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Text = $"SağlıkKapında - {PanelAdi}";

        var icerik = new Panel { Dock = DockStyle.Fill, BackColor = Renkler.AcikGri };
        var ozelIcerik = IcerikOlustur();
        if (ozelIcerik != null)
        {
            ozelIcerik.Dock = DockStyle.Fill;
            icerik.Controls.Add(ozelIcerik);
        }
        else
        {
            icerik.Controls.Add(Arayuz.Etiket($"Merhaba {Kullanici.Ad} {Kullanici.Soyad},", 20, true, Renkler.Lacivert, new Point(32, 28)));
            icerik.Controls.Add(Arayuz.Etiket("Bu panelin ekranları sıradaki adımlarda tasarlanacak.", 12, false, Renkler.Gri, new Point(34, 80)));
        }

        var yan = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = Renkler.Lacivert };
        yan.Controls.Add(Arayuz.Etiket("SağlıkKapında", 16, true, Color.White, new Point(24, 30)));
        yan.Controls.Add(Arayuz.Etiket(PanelAdi, 10.5f, false, Color.FromArgb(191, 210, 245), new Point(26, 66)));
        yan.Controls.Add(Arayuz.Etiket($"{Kullanici.Ad} {Kullanici.Soyad}", 10, false, Color.White, new Point(26, 110)));

        var btnCikis = Arayuz.AnaButon("Çıkış Yap", Point.Empty, new Size(240, 52));
        btnCikis.Dock = DockStyle.Bottom;
        btnCikis.Click += (_, _) =>
        {
            Oturum.Aktif = null;
            Oturum.YenidenGiris = true;
            Close();
        };
        yan.Controls.Add(btnCikis);

        Controls.Add(icerik);
        Controls.Add(yan);
    }
}
