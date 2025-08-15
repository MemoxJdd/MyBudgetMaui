// File: Pages/HarcamaGirisPage.xaml.cs
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Input;

using Microsoft.Data.SqlClient;
using Microsoft.Maui.Controls;

using MyBudgetMaui;
using MyBudgetMaui.Helpers;

namespace MyBudgetMaui.Pages
{
   
    public partial class HarcamaGirisPage : ContentPage
    {
        public ICommand GoHomeCommand { get; }
        public ObservableCollection<HarcamaRow> Harcamalar { get; } = new();
        private HarcamaRow? _selected;

        public HarcamaGirisPage()
        {
            InitializeComponent();
            GoHomeCommand = new Command(async () => await Navigation.PopToRootAsync());
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (DpTarih.Date == default) DpTarih.Date = DateTime.Today;
            await ReferanslariYukleAsync();
            await HarcamalariYukleAsync();
           
        }
        protected override bool OnBackButtonPressed()
        {
            MainThread.BeginInvokeOnMainThread(async () => await Navigation.PopToRootAsync());
            return true; // varsayýlan davranýþý engelle
        }
        // --- REFERANSLAR: Kisiler, Kartlar, Kategoriler, Marketler ---
        private async Task ReferanslariYukleAsync()
        {
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                // Kisiler
                var kisiler = new ObservableCollection<PickItem>();
                using (var cmd = new SqlCommand("SELECT Id, Ad FROM Kisiler ORDER BY Ad", conn))
                using (var rdr = await cmd.ExecuteReaderAsync())
                    while (await rdr.ReadAsync())
                        kisiler.Add(new PickItem { Id = rdr.GetInt32(0), Name = rdr.IsDBNull(1) ? "" : rdr.GetString(1) });
                PckKisi.ItemsSource = kisiler;

                // Kartlar
                var kartlar = new ObservableCollection<PickItem>();
                using (var cmd = new SqlCommand("SELECT Id, KartAdi FROM Kartlar ORDER BY KartAdi", conn))
                using (var rdr = await cmd.ExecuteReaderAsync())
                    while (await rdr.ReadAsync())
                        kartlar.Add(new PickItem { Id = rdr.GetInt32(0), Name = rdr.IsDBNull(1) ? "" : rdr.GetString(1) });
                PckKart.ItemsSource = kartlar;

                // Kategoriler (sütun Ad)
                var kategoriler = new ObservableCollection<PickItem>();
                using (var cmd = new SqlCommand("SELECT Id, Ad FROM Kategoriler ORDER BY Ad", conn))
                using (var rdr = await cmd.ExecuteReaderAsync())
                    while (await rdr.ReadAsync())
                        kategoriler.Add(new PickItem { Id = rdr.GetInt32(0), Name = rdr.IsDBNull(1) ? "" : rdr.GetString(1) });
                PckKategori.ItemsSource = kategoriler;

                // Marketler (opsiyonel seçim)
                var marketler = new ObservableCollection<PickItem>();
                using (var cmd = new SqlCommand("SELECT Id, Ad FROM Marketler ORDER BY Ad", conn))
                using (var rdr = await cmd.ExecuteReaderAsync())
                    while (await rdr.ReadAsync())
                        marketler.Add(new PickItem { Id = rdr.GetInt32(0), Name = rdr.IsDBNull(1) ? "" : rdr.GetString(1) });
                PckMarket.ItemsSource = marketler;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
        }

        // --- LÝSTELE ---
        private async Task HarcamalariYukleAsync()
        {
            SetBusy(true);
            Harcamalar.Clear();
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string sql = @"
SELECT h.Id, h.KisiId, h.KartId, h.KategoriId, h.MarketId,
       h.Tutar, h.Tarih, h.Aciklama, h.OrtakMi, h.TaksitSayisi,
       ki.Ad AS KisiAd, ka.KartAdi AS KartAdi, kt.Ad AS KategoriAdi, mk.Ad AS MarketAdi
FROM dbo.Harcamalar h
JOIN dbo.Kisiler   ki ON ki.Id = h.KisiId
JOIN dbo.Kartlar   ka ON ka.Id = h.KartId
JOIN dbo.Kategoriler kt ON kt.Id = h.KategoriId
LEFT JOIN dbo.Marketler mk ON mk.Id = h.MarketId
ORDER BY h.Tarih DESC, h.Id DESC";

                using var cmd = new SqlCommand(sql, conn);
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    Harcamalar.Add(new HarcamaRow
                    {
                        Id = rdr.GetInt32(0),
                        KisiId = rdr.GetInt32(1),
                        KartId = rdr.GetInt32(2),
                        KategoriId = rdr.GetInt32(3),
                        MarketId = rdr.IsDBNull(4) ? (int?)null : rdr.GetInt32(4),
                        Tutar = rdr.IsDBNull(5) ? 0m : rdr.GetDecimal(5),
                        Tarih = rdr.IsDBNull(6) ? DateTime.MinValue : rdr.GetDateTime(6),
                        Aciklama = rdr.IsDBNull(7) ? string.Empty : rdr.GetString(7),
                        OrtakMi = !rdr.IsDBNull(8) && rdr.GetBoolean(8),
                        TaksitSayisi = rdr.IsDBNull(9) ? 1 : rdr.GetInt32(9),
                        KisiAd = rdr.IsDBNull(10) ? string.Empty : rdr.GetString(10),
                        KartAdi = rdr.IsDBNull(11) ? string.Empty : rdr.GetString(11),
                        KategoriAdi = rdr.IsDBNull(12) ? string.Empty : rdr.GetString(12),
                        MarketAdi = rdr.IsDBNull(13) ? string.Empty : rdr.GetString(13)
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
            }
        }

        // --- KAYDET / GÜNCELLE ---
        private async void BtnKaydet_Clicked(object? sender, EventArgs e)
        {
            var kisi   = PckKisi.SelectedItem as PickItem;
            var kart   = PckKart.SelectedItem as PickItem;
            var kat    = PckKategori.SelectedItem as PickItem;
            var market = PckMarket.SelectedItem as PickItem; // opsiyonel

            if (kisi == null)  { await DisplayAlert("Uyarý", "Kiþi seçiniz.", "Tamam"); return; }
            if (kart == null)  { await DisplayAlert("Uyarý", "Kart seçiniz.", "Tamam"); return; }
            if (kat  == null)  { await DisplayAlert("Uyarý", "Kategori seçiniz.", "Tamam"); return; }

            if (!TryParseDecimal(TxtTutar.Text, out var tutar) || tutar <= 0)
            { await DisplayAlert("Uyarý","Geçerli bir tutar giriniz.","Tamam"); return; }

            int taksitSayisi = (int)StpTaksit.Value;   // XAML’deki Stepper
            var tarih    = DpTarih.Date;
            var ortak    = SwOrtak.IsToggled;
            var aciklama = TxtAciklama.Text?.Trim() ?? string.Empty;

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                if (_selected is null)
                {
                    // EKLE
                    const string insertSql = @"
INSERT INTO dbo.Harcamalar
(KisiId, KartId, KategoriId, MarketId, Tutar, Tarih, Aciklama, OrtakMi, TaksitSayisi)
VALUES (@kisi, @kart, @kat, @market, @tutar, @tarih, @aciklama, @ortak, @taksit);
SELECT CAST(SCOPE_IDENTITY() AS int);";
                    using var cmd = new SqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@kisi", kisi.Id);
                    cmd.Parameters.AddWithValue("@kart", kart.Id);
                    cmd.Parameters.AddWithValue("@kat",  kat.Id);
                    cmd.Parameters.AddWithValue("@market", (object?)market?.Id ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tutar", tutar);
                    cmd.Parameters.AddWithValue("@tarih", tarih);
                    cmd.Parameters.AddWithValue("@aciklama", (object)aciklama ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ortak", ortak);
                    cmd.Parameters.AddWithValue("@taksit", taksitSayisi);

                    var newIdObj = await cmd.ExecuteScalarAsync();
                    var harcamaId = (newIdObj is int i) ? i : Convert.ToInt32(newIdObj);

                    // <<< YENÝ: MarketId'yi DB'den geri oku (garantili)
                    var marketIdDb = await GetHarcamaMarketIdAsync(conn, harcamaId);

                   
                    // TAKSÝT OLUÞTUR
                    await TaksitleriOlusturAsync(conn, harcamaId, kisi.Id, market?.Id, tutar, taksitSayisi, tarih);

                    // UI’ye ekle
                    Harcamalar.Insert(0, new HarcamaRow
                    {
                        Id = harcamaId,
                        KisiId = kisi.Id, KisiAd = kisi.Name,
                        KartId = kart.Id, KartAdi = kart.Name,
                        KategoriId = kat.Id, KategoriAdi = kat.Name,
                        MarketId = market?.Id, MarketAdi = market?.Name ?? string.Empty,
                        Tutar = tutar, Tarih = tarih,
                        Aciklama = aciklama, OrtakMi = ortak,
                        TaksitSayisi = taksitSayisi
                    });

                    await DisplayAlert("Bilgi", taksitSayisi > 1 ? "Harcama ve taksitler eklendi." : "Harcama eklendi.", "Tamam");
                }
                else
                {
                    // GÜNCELLE
                    const string updateSql = @"
UPDATE dbo.Harcamalar
SET KisiId=@kisi, KartId=@kart, KategoriId=@kat, MarketId=@market, Tutar=@tutar, Tarih=@tarih,
    Aciklama=@aciklama, OrtakMi=@ortak, TaksitSayisi=@taksit
WHERE Id=@id";
                    using var cmd = new SqlCommand(updateSql, conn);
                    cmd.Parameters.AddWithValue("@kisi", kisi.Id);
                    cmd.Parameters.AddWithValue("@kart", kart.Id);
                    cmd.Parameters.AddWithValue("@kat",  kat.Id);
                    cmd.Parameters.AddWithValue("@market", (object?)market?.Id ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tutar", tutar);
                    cmd.Parameters.AddWithValue("@tarih", tarih);
                    cmd.Parameters.AddWithValue("@aciklama", (object)aciklama ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ortak", ortak);
                    cmd.Parameters.AddWithValue("@taksit", taksitSayisi);
                    cmd.Parameters.AddWithValue("@id", _selected.Id);
                    await cmd.ExecuteNonQueryAsync();

                    // Ýstersen: Taksit sayýsý deðiþtiyse var olan taksitleri yeniden oluþturma akýþýný ekleyebiliriz.
                    // (Kullanýcý onayýna baðlý sil-yarat). Þimdilik sadece harcamayý güncelliyoruz.

                    // UI refresh
                    _selected.KisiId = kisi.Id; _selected.KisiAd = kisi.Name;
                    _selected.KartId = kart.Id; _selected.KartAdi = kart.Name;
                    _selected.KategoriId = kat.Id; _selected.KategoriAdi = kat.Name;
                    _selected.MarketId = market?.Id; _selected.MarketAdi = market?.Name ?? string.Empty;
                    _selected.Tutar = tutar; _selected.Tarih = tarih;
                    _selected.Aciklama = aciklama; _selected.OrtakMi = ortak;
                    _selected.TaksitSayisi = taksitSayisi;

                    var idx = Harcamalar.IndexOf(_selected);
                    if (idx >= 0) { Harcamalar.RemoveAt(idx); Harcamalar.Insert(idx, _selected); }

                    await DisplayAlert("Bilgi", "Harcama güncellendi.", "Tamam");
                }

                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                await DisplayAlert("Uyarý", "Benzer bir kayýt zaten var.", "Tamam");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
            finally { SetBusy(false); }
        }

        private static async Task<int?> GetHarcamaMarketIdAsync(SqlConnection conn, int harcamaId)
        {
            using var cmd = new SqlCommand("SELECT MarketId FROM dbo.Harcamalar WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", harcamaId);
            var v = await cmd.ExecuteScalarAsync();
            return v == null || v == DBNull.Value ? (int?)null : Convert.ToInt32(v);
        }

        // --- SÝL ---
        private async void BtnSil_Clicked(object? sender, EventArgs e)
        {
            if (_selected is null) { await DisplayAlert("Uyarý", "Silmek için listeden bir kayýt seçin.", "Tamam"); return; }

            var onay = await DisplayAlert("Onay", $"Seçili harcama silinsin mi?", "Evet", "Hayýr");
            if (!onay) return;

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                // Eðer Harcama silinince ona baðlý Taksitler için FK CASCADE yoksa, önce taksitleri silebilirsiniz:
                // using (var c = new SqlCommand("DELETE FROM dbo.Taksitler WHERE HarcamaId=@hid", conn)) { ... }

                const string delSql = "DELETE FROM dbo.Harcamalar WHERE Id=@id";
                using var cmd = new SqlCommand(delSql, conn);
                cmd.Parameters.AddWithValue("@id", _selected.Id);
                await cmd.ExecuteNonQueryAsync();

                Harcamalar.Remove(_selected);
                _selected = null;
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 547) // FK baðlý satýr
            {
                await DisplayAlert("Uyarý", "Bu harcamaya baðlý taksit/baþka kayýtlar olduðundan silinemez.", "Tamam");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
            finally { SetBusy(false); }
        }

        private async void BtnYenile_Clicked(object? sender, EventArgs e) => await HarcamalariYukleAsync();

        // --- SEÇÝM ---
        private void HarcamalarView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            BtnGuncelle.IsEnabled = _selected != null;
            _selected = e.CurrentSelection?.Count > 0 ? e.CurrentSelection[0] as HarcamaRow : null;

            if (_selected is null)
            {
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                return;
            }

            BtnSil.IsEnabled = true;
            BtnKaydet.Text = "Güncelle";

            SeciliYap(PckKisi, _selected.KisiId);
            SeciliYap(PckKart, _selected.KartId);
            SeciliYap(PckKategori, _selected.KategoriId);
            if (_selected.MarketId.HasValue)
                SeciliYap(PckMarket, _selected.MarketId.Value);
            else
                PckMarket.SelectedIndex = -1;

            TxtTutar.Text = _selected.Tutar.ToString("N2", CultureInfo.CurrentCulture);
            DpTarih.Date = _selected.Tarih == DateTime.MinValue ? DateTime.Today : _selected.Tarih;
            SwOrtak.IsToggled = _selected.OrtakMi;
            TxtAciklama.Text = _selected.Aciklama;

            // Stepper / label
            if (_selected.TaksitSayisi < StpTaksit.Minimum || _selected.TaksitSayisi > StpTaksit.Maximum)
                StpTaksit.Value = 1;
            else
                StpTaksit.Value = _selected.TaksitSayisi;

            LblTaksit.Text = _selected.TaksitSayisi.ToString();
        }

        private void BtnTemizle_Clicked(object? sender, EventArgs e)
        {
            _selected = null;
            BtnSil.IsEnabled = false;
            BtnKaydet.Text = "Ekle";
            TemizleForm();
            BtnGuncelle.IsEnabled = false;
        }

        private async void BtnGuncelle_Clicked(object? sender, EventArgs e)
        {
            if (_selected is null)
            {
                await DisplayAlert("Uyarý", "Güncellemek için listeden bir kayýt seçin.", "Tamam");
                return;
            }

            var kisi = PckKisi.SelectedItem as PickItem;
            var kart = PckKart.SelectedItem as PickItem;
            var kat = PckKategori.SelectedItem as PickItem;
            var market = PckMarket.SelectedItem as PickItem;

            if (kisi == null) { await DisplayAlert("Uyarý", "Kiþi seçiniz.", "Tamam"); return; }
            if (kart == null) { await DisplayAlert("Uyarý", "Kart seçiniz.", "Tamam"); return; }
            if (kat == null) { await DisplayAlert("Uyarý", "Kategori seçiniz.", "Tamam"); return; }
            if (!TryParseDecimal(TxtTutar.Text, out var tutar) || tutar <= 0)
            { await DisplayAlert("Uyarý", "Geçerli bir tutar giriniz.", "Tamam"); return; }

            int taksitSayisi = (int)StpTaksit.Value;
            var tarih = DpTarih.Date;
            var ortak = SwOrtak.IsToggled;
            var aciklama = TxtAciklama.Text?.Trim() ?? string.Empty;

            // Eski deðerlerle karþýlaþtýr
            var eski = _selected;
            bool marketDegisti = (market?.Id != eski.MarketId);
            bool sayiDegisti = (taksitSayisi != eski.TaksitSayisi);
            bool tutarDegisti = (tutar != eski.Tutar);
            bool tarihDegisti = (tarih != eski.Tarih);

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                // 1) Harcamayý güncelle
                const string updateSql = @"
UPDATE dbo.Harcamalar
SET KisiId=@kisi, KartId=@kart, KategoriId=@kat, MarketId=@market, Tutar=@tutar, Tarih=@tarih,
    Aciklama=@aciklama, OrtakMi=@ortak, TaksitSayisi=@taksit
WHERE Id=@id";
                using (var cmd = new SqlCommand(updateSql, conn))
                {
                    cmd.Parameters.AddWithValue("@kisi", kisi.Id);
                    cmd.Parameters.AddWithValue("@kart", kart.Id);
                    cmd.Parameters.AddWithValue("@kat", kat.Id);
                    cmd.Parameters.AddWithValue("@market", (object?)market?.Id ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tutar", tutar);
                    cmd.Parameters.AddWithValue("@tarih", tarih);
                    cmd.Parameters.AddWithValue("@aciklama", (object)aciklama ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ortak", ortak);
                    cmd.Parameters.AddWithValue("@taksit", taksitSayisi);
                    cmd.Parameters.AddWithValue("@id", eski.Id);
                    await cmd.ExecuteNonQueryAsync();
                }

                // 2) Taksitleri senkronize et
                if (sayiDegisti || tutarDegisti || tarihDegisti)
                {
                    // Sil ve yeniden oluþtur
                    await TaksitleriSilAsync(conn, eski.Id);
                    var marketIdDb = await GetHarcamaMarketIdAsync(conn, eski.Id);
                    await TaksitleriOlusturAsync(conn, eski.Id, kisi.Id, marketIdDb, tutar, taksitSayisi, tarih);
                }
                else if (marketDegisti)
                {
                    // Sadece market deðiþtiyse, mevcut taksitlerde MarketId'yi güncelle (Ödendi bilgisi korunur)
                    var marketIdDb = await GetHarcamaMarketIdAsync(conn, eski.Id);
                    await TaksitlerMarketSetAsync(conn, eski.Id, marketIdDb);
                }

                // 3) Listeyi baþtan yükle ki sýralama düzgün olsun
                await HarcamalariYukleAsync();

                await DisplayAlert("Bilgi", "Harcama güncellendi.", "Tamam");
                // Formu temizle
                BtnSil.IsEnabled = false;
                BtnGuncelle.IsEnabled = false;
                _selected = null;
                TemizleForm();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static async Task TaksitleriSilAsync(SqlConnection conn, int harcamaId)
        {
            using var cmd = new SqlCommand("DELETE FROM dbo.Taksitler WHERE HarcamaId=@hid", conn);
            cmd.Parameters.AddWithValue("@hid", harcamaId);
            await cmd.ExecuteNonQueryAsync();
        }

        private static async Task TaksitlerMarketSetAsync(SqlConnection conn, int harcamaId, int? marketId)
        {
            using var cmd = new SqlCommand(
                "UPDATE dbo.Taksitler SET MarketId=@m WHERE HarcamaId=@hid", conn);
            cmd.Parameters.AddWithValue("@hid", harcamaId);
            cmd.Parameters.AddWithValue("@m", (object?)marketId ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
        }
        private async void ToolbarHome_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopToRootAsync(); // Ana menüye dön
        }

        private void TemizleForm()
        {
            PckKisi.SelectedIndex = -1;
            PckKart.SelectedIndex = -1;
            PckKategori.SelectedIndex = -1;
            PckMarket.SelectedIndex = -1;
            TxtTutar.Text = string.Empty;
            DpTarih.Date = DateTime.Today;
            SwOrtak.IsToggled = false;
            TxtAciklama.Text = string.Empty;
            StpTaksit.Value = 1;
            LblTaksit.Text = "1";
            HarcamalarView.SelectedItem = null;
        }

        private void SeciliYap(Picker picker, int id)
        {
            if (picker?.ItemsSource is ObservableCollection<PickItem> list)
            {
                for (int i = 0; i < list.Count; i++)
                    if (list[i].Id == id) { picker.SelectedIndex = i; return; }
            }
        }

        // Stepper event (XAML: ValueChanged="StpTaksit_ValueChanged")
        private void StpTaksit_ValueChanged(object? sender, ValueChangedEventArgs e)
            => LblTaksit.Text = ((int)e.NewValue).ToString();

        // --- Yardýmcýlar ---
        private static bool TryParseDecimal(string? s, out decimal value)
        {
            // TR ve EN formatlarýnda dene; sonra invariant
            var cultures = new[]
            {
                CultureInfo.CurrentCulture,
                new CultureInfo("tr-TR"),
                new CultureInfo("en-US"),
                CultureInfo.InvariantCulture
            };
            foreach (var c in cultures)
                if (decimal.TryParse(s ?? "", NumberStyles.Number, c, out value))
                    return true;
            value = 0m;
            return false;
        }

        private void SetBusy(bool isBusy)
        {
            // XAML'deki ActivityIndicator x:Name="Busy"
            var busy = this.FindByName<ActivityIndicator>("Busy");
            if (busy != null) { busy.IsVisible = isBusy; busy.IsRunning = isBusy; }
        }

        // --- TAKSÝT ÜRETÝMÝ ---
        private static async Task TaksitleriOlusturAsync(
            SqlConnection conn, int harcamaId, int kisiId, int? marketId,
            decimal toplamTutar, int taksitSayisi, DateTime harcamaTarihi)
        {
            if (taksitSayisi <= 1) return;

            decimal pay = Math.Round(toplamTutar / taksitSayisi, 2, MidpointRounding.AwayFromZero);
            decimal toplam = pay * taksitSayisi;
            decimal fark = Math.Round(toplamTutar - toplam, 2, MidpointRounding.AwayFromZero); // ±0.01 olabilir

            using var tran = await conn.BeginTransactionAsync();
            try
            {
                for (int no = 1; no <= taksitSayisi; no++)
                {
                    var odeme = pay + (no == taksitSayisi ? fark : 0m);

                    // Ay bilgisi (yyyy-MM) — ayný aydan baþlar
                    var ayDate = harcamaTarihi.AddMonths(no - 1);
                    var ayStr = ayDate.ToString("yyyy-MM");

                    using var cmd = new SqlCommand(@"
INSERT INTO dbo.Taksitler (HarcamaId, KisiId, Tutar, TaksitNo, Ay, Tarih, MarketId)
VALUES (
  @harcama, @kisi, @tutar, @no, @ay, @tarih,
  COALESCE(@market, (SELECT MarketId FROM dbo.Harcamalar WHERE Id=@harcama))
);", conn, (SqlTransaction)tran);

                    cmd.Parameters.AddWithValue("@harcama", harcamaId);
                    cmd.Parameters.AddWithValue("@kisi", kisiId);
                    cmd.Parameters.AddWithValue("@tutar", odeme);
                    cmd.Parameters.AddWithValue("@no", no);
                    cmd.Parameters.AddWithValue("@ay", ayStr);
                    cmd.Parameters.AddWithValue("@tarih", harcamaTarihi);
                    cmd.Parameters.AddWithValue("@market", (object?)marketId ?? DBNull.Value);

                    await cmd.ExecuteNonQueryAsync();
                }

                await tran.CommitAsync();
            }
            catch
            {
                await tran.RollbackAsync();
                throw;
            }
        }
    }

    // --- ViewModel satýr tipleri ---
    public class PickItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public override string ToString() => Name;
    }

    public class HarcamaRow
    {
        public int Id { get; set; }
        public int KisiId { get; set; }
        public int KartId { get; set; }
        public int KategoriId { get; set; }
        public int? MarketId { get; set; }
        public decimal Tutar { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; } = string.Empty;
        public bool OrtakMi { get; set; }
        public int TaksitSayisi { get; set; } = 1;

        public string KisiAd { get; set; } = string.Empty;
        public string KartAdi { get; set; } = string.Empty;
        public string KategoriAdi { get; set; } = string.Empty;
        public string MarketAdi { get; set; } = string.Empty;
    }
}
