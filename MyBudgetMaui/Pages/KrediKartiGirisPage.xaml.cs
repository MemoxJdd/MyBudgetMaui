using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Data.SqlClient;
using MyBudgetMaui;

namespace MyBudgetMaui.Pages
{
    public partial class KrediKartiGirisPage : ContentPage
    {
        public ObservableCollection<KrediKartRow> Kartlar { get; } = new();
        private KrediKartRow? _selected;

        public KrediKartiGirisPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            HazirlaGunPickers();
            await BankaVeKisileriYukleAsync();
            await KartlariYukleAsync();
        }

        private void HazirlaGunPickers()
        {
            if (PckKesim.Items.Count == 0)
            {
                for (int i = 1; i <= 31; i++)
                {
                    PckKesim.Items.Add(i.ToString());
                    PckSonOdeme.Items.Add(i.ToString());
                }
            }
        }

        private async Task BankaVeKisileriYukleAsync()
        {
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                // Bankalar
                PckBanka.ItemsSource = null;
                var bankalar = new ObservableCollection<Option>();
                using (var cmd = new SqlCommand("SELECT Id, BankaAdi FROM Bankalar ORDER BY BankaAdi", conn))
                using (var rdr = await cmd.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        bankalar.Add(new Option { Id = rdr.GetInt32(0), Name = rdr.IsDBNull(1) ? "" : rdr.GetString(1) });
                    }
                }
                PckBanka.ItemsSource = bankalar;

                // Kisiler
                PckSahip.ItemsSource = null;
                var kisiler = new ObservableCollection<Option>();
                using (var cmd = new SqlCommand("SELECT Id, Ad FROM Kisiler ORDER BY Ad", conn))
                using (var rdr = await cmd.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        kisiler.Add(new Option { Id = rdr.GetInt32(0), Name = rdr.IsDBNull(1) ? "" : rdr.GetString(1) });
                    }
                }
                PckSahip.ItemsSource = kisiler;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
        }

        private async Task KartlariYukleAsync()
        {
            SetBusy(true);
            Kartlar.Clear();
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string sql = @"
SELECT k.Id, k.KartAdi, b.BankaAdi, s.Ad AS SahipAd, k.KesimGunu, k.SonOdemeGunu, k.BankaId, k.SahipId
FROM Kartlar k
JOIN Bankalar b ON b.Id = k.BankaId
JOIN Kisiler  s ON s.Id = k.SahipId
ORDER BY k.KartAdi";
                using var cmd = new SqlCommand(sql, conn);
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    Kartlar.Add(new KrediKartRow
                    {
                        Id = rdr.GetInt32(0),
                        KartAdi = rdr.IsDBNull(1) ? string.Empty : rdr.GetString(1),
                        BankaAdi = rdr.IsDBNull(2) ? string.Empty : rdr.GetString(2),
                        SahipAd = rdr.IsDBNull(3) ? string.Empty : rdr.GetString(3),
                        KesimGunu = rdr.IsDBNull(4) ? 0 : rdr.GetInt32(4),
                        SonOdemeGunu = rdr.IsDBNull(5) ? 0 : rdr.GetInt32(5),
                        BankaId = rdr.IsDBNull(6) ? 0 : rdr.GetInt32(6),
                        SahipId = rdr.IsDBNull(7) ? 0 : rdr.GetInt32(7)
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

        private async void BtnKaydet_Clicked(object? sender, EventArgs e)
        {
            var kartAdi = TxtKartAdi.Text?.Trim();
            var bankaOpt = PckBanka.SelectedItem as Option;
            var sahipOpt = PckSahip.SelectedItem as Option;
            var kesim = PckKesim.SelectedIndex >= 0 ? int.Parse(PckKesim.Items[PckKesim.SelectedIndex]) : 0;
            var son = PckSonOdeme.SelectedIndex >= 0 ? int.Parse(PckSonOdeme.Items[PckSonOdeme.SelectedIndex]) : 0;

            if (string.IsNullOrWhiteSpace(kartAdi))
            {
                await DisplayAlert("Uyarý", "Kart adýný girin.", "Tamam"); return;
            }
            if (bankaOpt == null)
            {
                await DisplayAlert("Uyarý", "Banka seçin.", "Tamam"); return;
            }
            if (sahipOpt == null)
            {
                await DisplayAlert("Uyarý", "Kart sahibini seçin.", "Tamam"); return;
            }
            if (kesim < 1 || kesim > 31 || son < 1 || son > 31)
            {
                await DisplayAlert("Uyarý", "Kesim/son ödeme günü 1-31 olmalý.", "Tamam"); return;
            }

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                if (_selected is null)
                {
                    const string insertSql = @"
INSERT INTO Kartlar (KartAdi, BankaId, SahipId, KesimGunu, SonOdemeGunu)
VALUES (@adi, @banka, @sahip, @kesim, @son);
SELECT CAST(SCOPE_IDENTITY() AS int);";
                    using var cmd = new SqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@adi", kartAdi);
                    cmd.Parameters.AddWithValue("@banka", bankaOpt.Id);
                    cmd.Parameters.AddWithValue("@sahip", sahipOpt.Id);
                    cmd.Parameters.AddWithValue("@kesim", kesim);
                    cmd.Parameters.AddWithValue("@son", son);

                    var newIdObj = await cmd.ExecuteScalarAsync();
                    var newId = (newIdObj is int i) ? i : Convert.ToInt32(newIdObj);

                    Kartlar.Add(new KrediKartRow
                    {
                        Id = newId,
                        KartAdi = kartAdi,
                        BankaAdi = bankaOpt.Name,
                        SahipAd = sahipOpt.Name,
                        KesimGunu = kesim,
                        SonOdemeGunu = son,
                        BankaId = bankaOpt.Id,
                        SahipId = sahipOpt.Id
                    });
                    await DisplayAlert("Bilgi", "Kart eklendi.", "Tamam");
                }
                else
                {
                    const string updateSql = @"
UPDATE Kartlar
SET KartAdi=@adi, BankaId=@banka, SahipId=@sahip, KesimGunu=@kesim, SonOdemeGunu=@son
WHERE Id=@id";
                    using var cmd = new SqlCommand(updateSql, conn);
                    cmd.Parameters.AddWithValue("@adi", kartAdi);
                    cmd.Parameters.AddWithValue("@banka", bankaOpt.Id);
                    cmd.Parameters.AddWithValue("@sahip", sahipOpt.Id);
                    cmd.Parameters.AddWithValue("@kesim", kesim);
                    cmd.Parameters.AddWithValue("@son", son);
                    cmd.Parameters.AddWithValue("@id", _selected.Id);
                    await cmd.ExecuteNonQueryAsync();

                    _selected.KartAdi = kartAdi;
                    _selected.BankaAdi = bankaOpt.Name;
                    _selected.SahipAd = sahipOpt.Name;
                    _selected.KesimGunu = kesim;
                    _selected.SonOdemeGunu = son;
                    _selected.BankaId = bankaOpt.Id;
                    _selected.SahipId = sahipOpt.Id;

                    var idx = Kartlar.IndexOf(_selected);
                    if (idx >= 0)
                    {
                        Kartlar.RemoveAt(idx);
                        Kartlar.Insert(idx, _selected);
                    }
                    await DisplayAlert("Bilgi", "Kart güncellendi.", "Tamam");
                }

                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                await DisplayAlert("Uyarý", "Bu isimde bir kart zaten var.", "Tamam");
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

        private async void BtnSil_Clicked(object? sender, EventArgs e)
        {
            if (_selected is null)
            {
                await DisplayAlert("Uyarý", "Silmek için listeden bir kart seçin.", "Tamam");
                return;
            }

            var onay = await DisplayAlert("Onay", $"“{_selected.KartAdi}” silinsin mi?", "Evet", "Hayýr");
            if (!onay) return;

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string delSql = "DELETE FROM Kartlar WHERE Id=@id";
                using var cmd = new SqlCommand(delSql, conn);
                cmd.Parameters.AddWithValue("@id", _selected.Id);
                await cmd.ExecuteNonQueryAsync();

                Kartlar.Remove(_selected);
                _selected = null;
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                await DisplayAlert("Uyarý", "Bu karta baðlý harcama kayýtlarý olduðu için silinemez.", "Tamam");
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

        private async void BtnYenile_Clicked(object? sender, EventArgs e)
        {
            await BankaVeKisileriYukleAsync();
            await KartlariYukleAsync();
        }

        private void KartlarView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            _selected = e.CurrentSelection?.Count > 0 ? e.CurrentSelection[0] as KrediKartRow : null;

            if (_selected is null)
            {
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                return;
            }

            BtnSil.IsEnabled = true;
            BtnKaydet.Text = "Güncelle";

            TxtKartAdi.Text = _selected.KartAdi;

            SeciliYap(PckBanka, _selected.BankaId);
            SeciliYap(PckSahip, _selected.SahipId);

            PckKesim.SelectedIndex = _selected.KesimGunu >= 1 && _selected.KesimGunu <= 31 ? _selected.KesimGunu - 1 : -1;
            PckSonOdeme.SelectedIndex = _selected.SonOdemeGunu >= 1 && _selected.SonOdemeGunu <= 31 ? _selected.SonOdemeGunu - 1 : -1;
        }

        private void SeciliYap(Picker picker, int id)
        {
            if (picker?.ItemsSource is ObservableCollection<Option> list)
            {
                for (int i = 0; i < list.Count; i++)
                    if (list[i].Id == id) { picker.SelectedIndex = i; return; }
            }
        }

        private void BtnTemizle_Clicked(object? sender, EventArgs e)
        {
            _selected = null;
            BtnSil.IsEnabled = false;
            BtnKaydet.Text = "Ekle";
            TemizleForm();
        }

        private void TemizleForm()
        {
            TxtKartAdi.Text = string.Empty;
            PckBanka.SelectedIndex = -1;
            PckSahip.SelectedIndex = -1;
            PckKesim.SelectedIndex = -1;
            PckSonOdeme.SelectedIndex = -1;
            KartlarView.SelectedItem = null;
        }

        private void SetBusy(bool isBusy)
        {
            Busy.IsVisible = isBusy;
            Busy.IsRunning = isBusy;
        }
    }

    public class Option
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public override string ToString() => Name;
    }

    public class KrediKartRow
    {
        public int Id { get; set; }
        public string KartAdi { get; set; } = string.Empty;
        public string BankaAdi { get; set; } = string.Empty;
        public string SahipAd { get; set; } = string.Empty;
        public int KesimGunu { get; set; }
        public int SonOdemeGunu { get; set; }
        public int BankaId { get; set; }
        public int SahipId { get; set; }
    }
}
