using System;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Data.SqlClient;
using MyBudgetMaui.Models; // PickItem için

namespace MyBudgetMaui.Pages
{
    public partial class OdemelerPage : ContentPage
    {
        public ObservableCollection<OdemeRow> Odemeler { get; } = new();
        private OdemeRow? _selected;

        public OdemelerPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (DpTarih.Date == default)
                DpTarih.Date = DateTime.Today;

            LblDonem.Text = DonemFrom(DpTarih.Date);

            await ReferanslariYukleAsync();
            await OdemeleriYukleAsync();
        }

        // --- Yardýmcýlar ---
        private static string DonemFrom(DateTime d) => d.ToString("yyyy-MM");

        private static bool TryParseDecimal(string? s, out decimal value)
        {
            var cs = new[] { CultureInfo.CurrentCulture, new CultureInfo("tr-TR"), new CultureInfo("en-US"), CultureInfo.InvariantCulture };
            foreach (var c in cs)
                if (decimal.TryParse(s ?? "", NumberStyles.Number, c, out value)) return true;
            value = 0m; return false;
        }

        private void SetBusy(bool b) { Busy.IsVisible = b; Busy.IsRunning = b; }

        private void SeciliYap(Picker p, int id)
        {
            if (p?.ItemsSource is ObservableCollection<PickItem> list)
                for (int i = 0; i < list.Count; i++)
                    if (list[i].Id == id) { p.SelectedIndex = i; return; }
        }

        // --- Ref. listeleri ---
        private async Task ReferanslariYukleAsync()
        {
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                // Kisiler
                var kisiler = new ObservableCollection<PickItem>();
                using (var cmd = new SqlCommand("SELECT Id, Ad FROM dbo.Kisiler ORDER BY Ad", conn))
                using (var rdr = await cmd.ExecuteReaderAsync())
                    while (await rdr.ReadAsync())
                        kisiler.Add(new PickItem { Id = rdr.GetInt32(0), Name = rdr.IsDBNull(1) ? "" : rdr.GetString(1) });
                PckKisi.ItemsSource = kisiler;

                // Kartlar
                var kartlar = new ObservableCollection<PickItem>();
                using (var cmd = new SqlCommand("SELECT Id, KartAdi FROM dbo.Kartlar ORDER BY KartAdi", conn))
                using (var rdr = await cmd.ExecuteReaderAsync())
                    while (await rdr.ReadAsync())
                        kartlar.Add(new PickItem { Id = rdr.GetInt32(0), Name = rdr.IsDBNull(1) ? "" : rdr.GetString(1) });
                PckKart.ItemsSource = kartlar;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
        }

        // --- Liste ---
        private async Task OdemeleriYukleAsync()
        {
            SetBusy(true);
            Odemeler.Clear();

            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string sql = @"
SELECT o.Id,
       o.KisiId,  ki.Ad      AS KisiAd,
       o.KartId,  k.KartAdi  AS KartAdi,
       o.Tutar, o.Tarih, o.Donem, o.Aciklama
FROM dbo.Odemeler o
JOIN dbo.Kisiler ki    ON ki.Id = o.KisiId
LEFT JOIN dbo.Kartlar k ON k.Id = o.KartId
ORDER BY o.Tarih DESC, o.Id DESC";

                using var cmd = new SqlCommand(sql, conn);
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    Odemeler.Add(new OdemeRow
                    {
                        Id = rdr.GetInt32(0),
                        KisiId = rdr.GetInt32(1),
                        KisiAd = rdr.IsDBNull(2) ? "" : rdr.GetString(2),
                        KartId = rdr.IsDBNull(3) ? (int?)null : rdr.GetInt32(3),
                        KartAdi = rdr.IsDBNull(4) ? "" : rdr.GetString(4),
                        Tutar = rdr.IsDBNull(5) ? 0m : rdr.GetDecimal(5),
                        Tarih = rdr.IsDBNull(6) ? DateTime.MinValue : rdr.GetDateTime(6),
                        Donem = rdr.IsDBNull(7) ? "" : rdr.GetString(7),
                        Aciklama = rdr.IsDBNull(8) ? "" : rdr.GetString(8)
                    });
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
            finally { SetBusy(false); }
        }

        // --- Olaylar ---
        private void DpTarih_DateSelected(object? s, DateChangedEventArgs e)
            => LblDonem.Text = DonemFrom(e.NewDate);

        private async void BtnEkle_Clicked(object? sender, EventArgs e)
        {
            var kisi = PckKisi.SelectedItem as PickItem;
            var kart = PckKart.SelectedItem as PickItem;

            if (kisi == null) { await DisplayAlert("Uyarý", "Kiþi seçiniz.", "Tamam"); return; }
            if (!TryParseDecimal(TxtTutar.Text, out var tutar) || tutar <= 0)
            { await DisplayAlert("Uyarý", "Geçerli bir tutar giriniz.", "Tamam"); return; }

            var tarih = DpTarih.Date;
            var donem = DonemFrom(tarih);
            var aciklama = TxtAciklama.Text?.Trim() ?? string.Empty;

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string insertSql = @"
INSERT INTO dbo.Odemeler (KisiId, KartId, Tutar, Tarih, Donem, Aciklama)
VALUES (@kisi, @kart, @tutar, @tarih, @donem, @aciklama);
SELECT CAST(SCOPE_IDENTITY() AS int);";

                using var cmd = new SqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("@kisi", kisi.Id);
                cmd.Parameters.AddWithValue("@kart", (object?)kart?.Id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tutar", tutar);
                cmd.Parameters.AddWithValue("@tarih", tarih);
                cmd.Parameters.AddWithValue("@donem", donem);
                cmd.Parameters.AddWithValue("@aciklama", (object)aciklama ?? DBNull.Value);

                var newIdObj = await cmd.ExecuteScalarAsync();
                var id = (newIdObj is int i) ? i : Convert.ToInt32(newIdObj);

                Odemeler.Insert(0, new OdemeRow
                {
                    Id = id,
                    KisiId = kisi.Id,
                    KisiAd = kisi.Name,
                    KartId = kart?.Id,
                    KartAdi = kart?.Name ?? "",
                    Tutar = tutar,
                    Tarih = tarih,
                    Donem = donem,
                    Aciklama = aciklama
                });

                await DisplayAlert("Bilgi", "Ödeme eklendi.", "Tamam");
                TemizleForm();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
            finally { SetBusy(false); }
        }

        private async void BtnGuncelle_Clicked(object? sender, EventArgs e)
        {
            if (_selected is null) { await DisplayAlert("Uyarý", "Listeden bir kayýt seçin.", "Tamam"); return; }

            var kisi = PckKisi.SelectedItem as PickItem;
            var kart = PckKart.SelectedItem as PickItem;

            if (kisi == null) { await DisplayAlert("Uyarý", "Kiþi seçiniz.", "Tamam"); return; }
            if (!TryParseDecimal(TxtTutar.Text, out var tutar) || tutar <= 0)
            { await DisplayAlert("Uyarý", "Geçerli bir tutar giriniz.", "Tamam"); return; }

            var tarih = DpTarih.Date;
            var donem = DonemFrom(tarih);
            var aciklama = TxtAciklama.Text?.Trim() ?? string.Empty;

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string updateSql = @"
UPDATE dbo.Odemeler
SET KisiId=@kisi, KartId=@kart, Tutar=@tutar, Tarih=@tarih, Donem=@donem, Aciklama=@aciklama
WHERE Id=@id";
                using var cmd = new SqlCommand(updateSql, conn);
                cmd.Parameters.AddWithValue("@kisi", kisi.Id);
                cmd.Parameters.AddWithValue("@kart", (object?)kart?.Id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tutar", tutar);
                cmd.Parameters.AddWithValue("@tarih", tarih);
                cmd.Parameters.AddWithValue("@donem", donem);
                cmd.Parameters.AddWithValue("@aciklama", (object)aciklama ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", _selected.Id);
                await cmd.ExecuteNonQueryAsync();

                await OdemeleriYukleAsync();
                await DisplayAlert("Bilgi", "Ödeme güncellendi.", "Tamam");
                TemizleForm();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
            finally { SetBusy(false); }
        }

        private async void BtnSil_Clicked(object? sender, EventArgs e)
        {
            if (_selected is null) { await DisplayAlert("Uyarý", "Listeden bir kayýt seçin.", "Tamam"); return; }
            var onay = await DisplayAlert("Onay", "Kayýt silinsin mi?", "Evet", "Hayýr");
            if (!onay) return;

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();
                using var cmd = new SqlCommand("DELETE FROM dbo.Odemeler WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", _selected.Id);
                await cmd.ExecuteNonQueryAsync();
                Odemeler.Remove(_selected);
                _selected = null;
                BtnSil.IsEnabled = BtnGuncelle.IsEnabled = false;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
            finally { SetBusy(false); }
        }

        private async void BtnYenile_Clicked(object? sender, EventArgs e) => await OdemeleriYukleAsync();

        private void OdemelerView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            _selected = e.CurrentSelection?.Count > 0 ? e.CurrentSelection[0] as OdemeRow : null;
            BtnSil.IsEnabled = BtnGuncelle.IsEnabled = _selected != null;

            if (_selected == null) return;

            SeciliYap(PckKisi, _selected.KisiId);
            if (_selected.KartId.HasValue) SeciliYap(PckKart, _selected.KartId.Value); else PckKart.SelectedIndex = -1;

            TxtTutar.Text = _selected.Tutar.ToString("N2", CultureInfo.CurrentCulture);
            DpTarih.Date = _selected.Tarih == DateTime.MinValue ? DateTime.Today : _selected.Tarih;
            LblDonem.Text = _selected.Donem;
            TxtAciklama.Text = _selected.Aciklama ?? "";
        }

        private void BtnTemizle_Clicked(object? sender, EventArgs e) => TemizleForm();

        private void TemizleForm()
        {
            OdemelerView.SelectedItem = null;
            PckKisi.SelectedIndex = PckKart.SelectedIndex = -1;
            TxtTutar.Text = string.Empty;
            DpTarih.Date = DateTime.Today;
            LblDonem.Text = DonemFrom(DpTarih.Date);
            TxtAciklama.Text = string.Empty;
            BtnSil.IsEnabled = BtnGuncelle.IsEnabled = false;
        }

        // Toolbar - Ana Menü
        private async void ToolbarHome_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (Navigation?.NavigationStack?.Count > 1)
                    await Navigation.PopToRootAsync();
                else if (Application.Current.MainPage is NavigationPage nav &&
                         nav.Navigation.NavigationStack.Count > 1)
                    await nav.PopToRootAsync();
                else
                    Application.Current.MainPage = new NavigationPage(new AnaMenuPage());
            }
            catch { }
        }
    }

    // Liste satýrý modeli (ayný ad/özellikte baþka sýnýf varsa bunu kaldýrýn)
    public class OdemeRow
    {
        public int Id { get; set; }
        public int KisiId { get; set; }
        public int? KartId { get; set; }
        public decimal Tutar { get; set; }
        public DateTime Tarih { get; set; }
        public string Donem { get; set; } = "";
        public string? Aciklama { get; set; }

        public string KisiAd { get; set; } = "";
        public string KartAdi { get; set; } = "";
    }
}
