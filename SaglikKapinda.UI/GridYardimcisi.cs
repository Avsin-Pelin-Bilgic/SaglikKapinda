using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SaglikKapinda.Entities;

namespace SaglikKapinda.UI;

/// <summary>Grid kurulumunu tek yerde toplayan yardımcılar. Sütunlar açıkça tanımlanır (otomatik üretim kapalı).</summary>
public static class GridYardimcisi
{
    public static GridView Kur(GridControl grid, object kaynak)
    {
        var view = new GridView { GridControl = grid };
        view.OptionsBehavior.AutoPopulateColumns = false; // sütunları biz tanımlıyoruz, veri yenilenince bozulmasın
        grid.MainView = view;
        grid.ViewCollection.Add(view);
        grid.DataSource = kaynak;
        grid.Dock = DockStyle.Fill;

        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ColumnAutoWidth = true;
        view.OptionsBehavior.Editable = false;
        view.OptionsFind.AlwaysVisible = true;

        // Modern, sade görünüm
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.RowHeight = 42;
        view.ColumnPanelRowHeight = 40;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        view.Appearance.HeaderPanel.ForeColor = Renkler.Gri;
        view.Appearance.HeaderPanel.Options.UseFont = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.Row.Font = new Font("Segoe UI", 10f);
        view.Appearance.Row.Options.UseFont = true;
        return view;
    }

    public static void Kolon(GridView view, string alan, string baslik, int sira, int genislik = 0,
        string? bicim = null, FormatType tur = FormatType.Numeric)
    {
        GridColumn kolon = view.Columns.ColumnByFieldName(alan) ?? view.Columns.AddField(alan);
        kolon.Caption = baslik;
        kolon.Visible = true;
        kolon.VisibleIndex = sira;
        kolon.OptionsColumn.AllowEdit = false;
        if (genislik > 0) kolon.Width = genislik;
        if (bicim != null)
        {
            kolon.DisplayFormat.FormatType = tur;
            kolon.DisplayFormat.FormatString = bicim;
        }
    }

    /// <summary>Ekranda görünmeyen ama kodda kullanılan alanlar (örn. satır kimliği).</summary>
    public static void Gizle(GridView view, params string[] alanlar)
    {
        foreach (var alan in alanlar)
        {
            GridColumn kolon = view.Columns.ColumnByFieldName(alan) ?? view.Columns.AddField(alan);
            kolon.Visible = false;
        }
    }

    /// <summary>Sipariş durumuna göre satır arka plan rengi (yoksa null).</summary>
    public static Color? DurumRengi(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Alindi => Color.FromArgb(254, 249, 195),
        SiparisDurumu.Hazirlaniyor => Color.FromArgb(219, 234, 254),
        SiparisDurumu.Yolda => Color.FromArgb(237, 233, 254),
        SiparisDurumu.TeslimEdildi => Color.FromArgb(220, 252, 231),
        SiparisDurumu.Iptal => Color.FromArgb(241, 245, 249),
        _ => null
    };
}
