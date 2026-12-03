using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SaglikKapinda.Entities;

namespace SaglikKapinda.UI.Forms;

/// <summary>Stoğa yeni ilaç eklemek için küçük diyalog.</summary>
public class StokEkleFormu : XtraForm
{
    private readonly LookUpEdit _ilac = new();
    private readonly SpinEdit _adet = new();
    private readonly SpinEdit _kritik = new();

    public int SecilenIlacId => _ilac.EditValue is int id ? id : 0;
    public int Adet => (int)_adet.Value;
    public int KritikSeviye => (int)_kritik.Value;

    public StokEkleFormu(List<Ilac> ilaclar)
    {
        Text = "Stoğa İlaç Ekle";
        ClientSize = new Size(440, 330);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        Controls.Add(Arayuz.Etiket("İlaç", 10, true, Renkler.Lacivert, new Point(30, 24)));
        _ilac.Location = new Point(30, 50);
        _ilac.Width = 380;
        _ilac.Properties.DataSource = ilaclar;
        _ilac.Properties.DisplayMember = "Ad";
        _ilac.Properties.ValueMember = "Id";
        _ilac.Properties.Columns.Add(new LookUpColumnInfo("Ad", "İlaç"));
        _ilac.Properties.ShowHeader = false;
        _ilac.Properties.NullText = "İlaç seçin...";
        Controls.Add(_ilac);

        Controls.Add(Arayuz.Etiket("Stok adedi", 10, true, Renkler.Lacivert, new Point(30, 100)));
        _adet.Location = new Point(30, 126);
        _adet.Width = 380;
        _adet.Properties.MinValue = 0;
        _adet.Properties.MaxValue = 100000;
        _adet.Properties.IsFloatValue = false;
        _adet.Value = 0;
        Controls.Add(_adet);

        Controls.Add(Arayuz.Etiket("Kritik seviye (altına düşünce uyarı)", 10, true, Renkler.Lacivert, new Point(30, 176)));
        _kritik.Location = new Point(30, 202);
        _kritik.Width = 380;
        _kritik.Properties.MinValue = 0;
        _kritik.Properties.MaxValue = 100000;
        _kritik.Properties.IsFloatValue = false;
        _kritik.Value = 10;
        Controls.Add(_kritik);

        var btnKaydet = Arayuz.AnaButon("Kaydet", new Point(30, 255), new Size(185, 42));
        btnKaydet.Click += Kaydet;
        Controls.Add(btnKaydet);

        var btnIptal = Arayuz.AnaButon("İptal", new Point(225, 255), new Size(185, 42), Renkler.Gri);
        btnIptal.DialogResult = DialogResult.Cancel;
        Controls.Add(btnIptal);

        AcceptButton = btnKaydet;
        CancelButton = btnIptal;
    }

    private void Kaydet(object? sender, EventArgs e)
    {
        if (SecilenIlacId == 0)
        {
            XtraMessageBox.Show("Lütfen bir ilaç seçiniz.", "SağlıkKapında", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
