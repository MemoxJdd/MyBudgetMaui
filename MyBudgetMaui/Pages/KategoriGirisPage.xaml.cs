// File: Pages/KategoriGirisPage.xaml.cs
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

using Microsoft.Data.SqlClient;
using Microsoft.Maui.Controls;

using MyBudgetMaui;
using MyBudgetMaui.Helpers;

namespace MyBudgetMaui.Pages
{
    public partial class KategoriGirisPage : ContentPage
    {
        public ICommand GoHomeCommand { get; }
        public ObservableCollection<KategoriRow> Kategoriler { get; } = new();
        private KategoriRow? _selected;

        public KategoriGirisPage()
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

        private async Task YukleAsync()
        {
            SetBusy(true);
            Kategoriler.Clear();
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                // Sütun: Ad  (alias ile XAML binding'i koruyoruz)
                const string sql = "SELECT Id, Ad AS KategoriAdi FROM Kategoriler ORDER BY Ad";
                using var cmd = new SqlCommand(sql, conn);
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    Kategoriler.Add(new KategoriRow
                    {
                        Id = rdr.GetInt32(0),
                        KategoriAdi = rdr.IsDBNull(1) ? string.Empty : rdr.GetString(1)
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
            var adi = TxtKategoriAdi.Text?.Trim();
            if (string.IsNullOrWhiteSpace(adi))
            {
                await DisplayAlert("Uyarý", "Kategori adý giriniz.", "Tamam");
                return;
            }

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                if (_selected is null)
                {
                    // Sütun: Ad
                    const string insertSql = @"INSERT INTO Kategoriler(Ad)
                                               VALUES(@adi);
                                               SELECT CAST(SCOPE_IDENTITY() AS int);";
                    using var cmd = new SqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@adi", adi);
                    var newIdObj = await cmd.ExecuteScalarAsync();
                    var newId = (newIdObj is int i) ? i : Convert.ToInt32(newIdObj);

                    Kategoriler.Add(new KategoriRow { Id = newId, KategoriAdi = adi });
                    await DisplayAlert("Bilgi", "Kayýt eklendi.", "Tamam");
                }
                else
                {
                    // Sütun: Ad
                    const string updateSql = @"UPDATE Kategoriler SET Ad=@adi WHERE Id=@id";
                    using var cmd = new SqlCommand(updateSql, conn);
                    cmd.Parameters.AddWithValue("@adi", adi);
                    cmd.Parameters.AddWithValue("@id", _selected.Id);
                    await cmd.ExecuteNonQueryAsync();

                    _selected.KategoriAdi = adi;
                    var idx = Kategoriler.IndexOf(_selected);
                    if (idx >= 0)
                    {
                        Kategoriler.RemoveAt(idx);
                        Kategoriler.Insert(idx, _selected);
                    }
                    await DisplayAlert("Bilgi", "Kayýt güncellendi.", "Tamam");
                }

                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                await DisplayAlert("Uyarý", "Ayný isimde kategori zaten mevcut.", "Tamam");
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
                await DisplayAlert("Uyarý", "Silmek için bir kayýt seçin.", "Tamam");
                return;
            }

            var onay = await DisplayAlert("Onay", $"“{_selected.KategoriAdi}” silinsin mi?", "Evet", "Hayýr");
            if (!onay) return;

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string delSql = "DELETE FROM Kategoriler WHERE Id=@id";
                using var cmd = new SqlCommand(delSql, conn);
                cmd.Parameters.AddWithValue("@id", _selected.Id);
                await cmd.ExecuteNonQueryAsync();

                Kategoriler.Remove(_selected);
                _selected = null;
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 547) // FK baðlý kayýt
            {
                await DisplayAlert("Uyarý", "Bu kategori harcamalarda kullanýlýyor; silinemez.", "Tamam");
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

        private async void BtnYenile_Clicked(object? sender, EventArgs e) => await YukleAsync();

        private void KategorilerView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            _selected = e.CurrentSelection?.Count > 0 ? e.CurrentSelection[0] as KategoriRow : null;

            if (_selected is null)
            {
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                return;
            }

            BtnSil.IsEnabled = true;
            BtnKaydet.Text = "Güncelle";
            TxtKategoriAdi.Text = _selected.KategoriAdi;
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
            TxtKategoriAdi.Text = string.Empty;
            KategorilerView.SelectedItem = null;
        }

        private void SetBusy(bool isBusy)
        {
            Busy.IsVisible = isBusy;
            Busy.IsRunning = isBusy;
        }
    }

    public class KategoriRow
    {
        public int Id { get; set; }
        public string KategoriAdi { get; set; } = string.Empty; // XAML binding'i koruyoruz
    }
}
