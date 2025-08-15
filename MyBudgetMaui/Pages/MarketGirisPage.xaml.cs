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
    public partial class MarketGirisPage : ContentPage
    {
        public ObservableCollection<MarketRow> Marketler { get; } = new();
        private MarketRow? _selected;
        public ICommand GoHomeCommand { get; }
        public MarketGirisPage()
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
            Marketler.Clear();
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string sql = "SELECT Id, Ad FROM Marketler ORDER BY Ad";
                using var cmd = new SqlCommand(sql, conn);
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    Marketler.Add(new MarketRow
                    {
                        Id = rdr.GetInt32(0),
                        Ad = rdr.IsDBNull(1) ? string.Empty : rdr.GetString(1)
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
            var ad = TxtAd.Text?.Trim();
            if (string.IsNullOrWhiteSpace(ad))
            {
                await DisplayAlert("Uyarý", "Market adý giriniz.", "Tamam");
                return;
            }

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                if (_selected is null)
                {
                    const string insertSql = @"INSERT INTO Marketler(Ad)
                                               VALUES(@ad);
                                               SELECT CAST(SCOPE_IDENTITY() AS int);";
                    using var cmd = new SqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@ad", ad);
                    var newIdObj = await cmd.ExecuteScalarAsync();
                    var newId = (newIdObj is int i) ? i : Convert.ToInt32(newIdObj);

                    Marketler.Add(new MarketRow { Id = newId, Ad = ad });
                    await DisplayAlert("Bilgi", "Kayýt eklendi.", "Tamam");
                }
                else
                {
                    const string updateSql = @"UPDATE Marketler SET Ad=@ad WHERE Id=@id";
                    using var cmd = new SqlCommand(updateSql, conn);
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@id", _selected.Id);
                    await cmd.ExecuteNonQueryAsync();

                    _selected.Ad = ad;
                    var idx = Marketler.IndexOf(_selected);
                    if (idx >= 0)
                    {
                        Marketler.RemoveAt(idx);
                        Marketler.Insert(idx, _selected);
                    }
                    await DisplayAlert("Bilgi", "Kayýt güncellendi.", "Tamam");
                }

                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                await DisplayAlert("Uyarý", "Ayný isimde market zaten mevcut.", "Tamam");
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
                await DisplayAlert("Uyarý", "Silmek için listeden bir kayýt seçin.", "Tamam");
                return;
            }

            var onay = await DisplayAlert("Onay", $"“{_selected.Ad}” silinsin mi?", "Evet", "Hayýr");
            if (!onay) return;

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string delSql = "DELETE FROM Marketler WHERE Id=@id";
                using var cmd = new SqlCommand(delSql, conn);
                cmd.Parameters.AddWithValue("@id", _selected.Id);
                await cmd.ExecuteNonQueryAsync();

                Marketler.Remove(_selected);
                _selected = null;
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 547) // FK baðlý kayýt (Harcamalar.MarketId)
            {
                await DisplayAlert("Uyarý", "Bu market harcamalarda kullanýlýyor; silinemez.", "Tamam");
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

        private void MarketlerView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            _selected = e.CurrentSelection?.Count > 0 ? e.CurrentSelection[0] as MarketRow : null;

            if (_selected is null)
            {
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                return;
            }

            BtnSil.IsEnabled = true;
            BtnKaydet.Text = "Güncelle";
            TxtAd.Text = _selected.Ad;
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
            TxtAd.Text = string.Empty;
            MarketlerView.SelectedItem = null;
        }

        private void SetBusy(bool isBusy)
        {
            Busy.IsVisible = isBusy;
            Busy.IsRunning = isBusy;
        }
    }

    public class MarketRow
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
    }
}
