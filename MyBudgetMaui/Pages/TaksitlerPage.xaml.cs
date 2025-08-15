using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

using Microsoft.Data.SqlClient;
using Microsoft.Maui.Controls;
using MyBudgetMaui.Helpers;
using MyBudgetMaui;

namespace MyBudgetMaui.Pages
{
    public partial class TaksitlerPage : ContentPage
    {
        public ObservableCollection<TaksitRow> Taksitler { get; } = new();
        private TaksitRow? _selected;
        private bool _yalnizOdenmemis = true;
        public ICommand GoHomeCommand { get; }
        public TaksitlerPage()
        {
            InitializeComponent();
            GoHomeCommand = new Command(async () => await NavHelpers.GoHome(this));
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await YukleAsync();
        }

        static string ReadStr(SqlDataReader r, int i)
    => r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i)) ?? "";

        static int ReadInt(SqlDataReader r, int i)
            => r.IsDBNull(i) ? 0 : Convert.ToInt32(r.GetValue(i));

        static decimal ReadDec(SqlDataReader r, int i)
            => r.IsDBNull(i) ? 0m : Convert.ToDecimal(r.GetValue(i));

        static DateTime ReadDt(SqlDataReader r, int i)
            => r.IsDBNull(i) ? DateTime.MinValue : Convert.ToDateTime(r.GetValue(i));

        static bool ReadBool(SqlDataReader r, int i)
        {
            if (r.IsDBNull(i)) return false;
            var t = r.GetFieldType(i);
            if (t == typeof(bool)) return r.GetBoolean(i);
            // bit/sayý olarak dönerse 0/1 kabul et
            return Convert.ToInt32(r.GetValue(i)) != 0;
        }



        private async Task YukleAsync()
        {
            SetBusy(true);
            Taksitler.Clear();
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                // *** ÖNEMLÝ NOT ***
                // Aþaðýdaki sütun adlarý sizin tabloda farklýysa (ör. SiraNo/TaksitNo, TaksitSayisi/ToplamTaksit,
                // OdemeTarihi/TaksitTarihi), sadece SELECT kýsmýndaki kolonlarý kendi adlarýnýza göre ayarlayýn.
                // Market bilgisi Harcamalar.MarketId üzerinden LEFT JOIN ile geliyor.
                var sql = @"
SELECT  t.Id,
        t.HarcamaId,
        t.TaksitNo,
        h.TaksitSayisi              AS ToplamTaksit,
        t.Tutar,
        t.Tarih                     AS OdemeTarihi,
        ISNULL(t.Odendi, 0)         AS OdenenMi,
        h.Tarih                     AS HarcamaTarihi,
        ki.Ad                       AS KisiAd,
        ka.KartAdi                  AS KartAdi,
        COALESCE(t.MarketId, h.MarketId) AS MarketId,
        mk.Ad                       AS MarketAdi
FROM dbo.Taksitler t
JOIN dbo.Harcamalar h ON h.Id = t.HarcamaId
JOIN dbo.Kisiler   ki ON ki.Id = h.KisiId
JOIN dbo.Kartlar   ka ON ka.Id = h.KartId
LEFT JOIN dbo.Marketler mk ON mk.Id = COALESCE(t.MarketId, h.MarketId)
";
                if (_yalnizOdenmemis)
                    sql += "WHERE ISNULL(t.Odendi,0)=0\n";   // <--- DÝKKAT: t.Odendi
                sql += "ORDER BY t.Tarih, t.Id";

                using var cmd = new SqlCommand(sql, conn);
                using var rdr = await cmd.ExecuteReaderAsync();


                while (await rdr.ReadAsync())
                {
                    Taksitler.Add(new TaksitRow
                    {
                        Id = ReadInt(rdr, 0),
                        HarcamaId = ReadInt(rdr, 1),
                        TaksitNo = ReadInt(rdr, 2),
                        ToplamTaksit = ReadInt(rdr, 3),
                        Tutar = ReadDec(rdr, 4),
                        OdemeTarihi = ReadDt(rdr, 5),
                        OdenenMi = ReadBool(rdr, 6),
                        HarcamaTarihi = ReadDt(rdr, 7),
                        KisiAd = ReadStr(rdr, 8),   // <— artýk int gelse bile sorun yok
                        KartAdi = ReadStr(rdr, 9),
                        MarketId = rdr.IsDBNull(10) ? (int?)null : ReadInt(rdr, 10),
                        MarketAdi = ReadStr(rdr, 11)
                    });


                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
            finally
            {
                SetBusy(false);
                GuncelleButonlar();
            }
        }

        private async void BtnYenile_Clicked(object? sender, EventArgs e) => await YukleAsync();
        private async void BtnFiltreOdenmemis_Clicked(object? sender, EventArgs e) { _yalnizOdenmemis = true; await YukleAsync(); }
        private async void BtnFiltreTum_Clicked(object? sender, EventArgs e) { _yalnizOdenmemis = false; await YukleAsync(); }

        private void TaksitlerView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            _selected = e.CurrentSelection?.Count > 0 ? e.CurrentSelection[0] as TaksitRow : null;
            GuncelleButonlar();
        }

        private void GuncelleButonlar()
        {
            var btnOde = this.FindByName<Button>("BtnOde");
            var btnGeriAl = this.FindByName<Button>("BtnGeriAl");
            if (btnOde != null) btnOde.IsEnabled = _selected != null && !_selected.OdenenMi;
            if (btnGeriAl != null) btnGeriAl.IsEnabled = _selected != null && _selected.OdenenMi;
        }


        private async void BtnOde_Clicked(object? sender, EventArgs e)
        {
            if (_selected == null) return;
            await OdenmeDurumuAyarlaAsync(_selected.Id, true);
        }

        private async void BtnGeriAl_Clicked(object? sender, EventArgs e)
        {
            if (_selected == null) return;
            await OdenmeDurumuAyarlaAsync(_selected.Id, false);
        }

        private async Task OdenmeDurumuAyarlaAsync(int taksitId, bool odenmis)
        {
            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string sql = "UPDATE Taksitler SET OdenenMi=@odendi WHERE Id=@id";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@odendi", odenmis);
                cmd.Parameters.AddWithValue("@id", taksitId);
                await cmd.ExecuteNonQueryAsync();

                // local listede güncelle
                var item = _selected;
                if (item != null)
                {
                    item.OdenenMi = odenmis;
                    var idx = Taksitler.IndexOf(item);
                    if (idx >= 0) { Taksitler.RemoveAt(idx); Taksitler.Insert(idx, item); }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
            finally
            {
                SetBusy(false);
                GuncelleButonlar();
            }
        }

        private void SetBusy(bool b)
        {
            var busy = this.FindByName<ActivityIndicator>("Busy");
            if (busy != null) { busy.IsVisible = b; busy.IsRunning = b; }
        }
    }

    public class TaksitRow
    {
        public int Id { get; set; }
        public int HarcamaId { get; set; }
        public int TaksitNo { get; set; }
        public int ToplamTaksit { get; set; }
        public decimal Tutar { get; set; }
        public DateTime OdemeTarihi { get; set; }
        public bool OdenenMi { get; set; }

        public DateTime HarcamaTarihi { get; set; }
        public string KisiAd { get; set; } = string.Empty;
        public string KartAdi { get; set; } = string.Empty;
        public int? MarketId { get; set; } // Nullable çünkü bazen market olmayabilir
        public string MarketAdi { get; set; } = string.Empty;

        // Görsellik için:
        public string TaksitNoToplam => $"{TaksitNo}/{ToplamTaksit}";
        public string OdenenMiLabel => OdenenMi ? "Ödendi" : "Bekliyor";
    }
}
