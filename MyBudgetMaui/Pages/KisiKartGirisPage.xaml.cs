using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

using Microsoft.Data.SqlClient;
using Microsoft.Maui.Controls;
using MyBudgetMaui.Helpers;

namespace MyBudgetMaui.Pages
{
    public partial class KisiKartGirisPage : ContentPage
    {
        private const string ConnectionString =
            "Server=192.168.1.14;Database=Budget;User Id=vs;Password=Vs9821!;TrustServerCertificate=True;";

        public ICommand GoHomeCommand { get; }
        public ObservableCollection<KisiRow> Kisiler { get; } = new();
        private KisiRow? _selected;

        public KisiKartGirisPage()
        {
            InitializeComponent();
            GoHomeCommand = new Command(async () => await Navigation.PopToRootAsync());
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
            Kisiler.Clear();
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                await conn.OpenAsync();

                const string sql = "SELECT Id, Ad, Rol FROM Kisiler ORDER BY Ad";
                using var cmd = new SqlCommand(sql, conn);
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    Kisiler.Add(new KisiRow
                    {
                        Id = rdr.GetInt32(0),
                        Ad = rdr.IsDBNull(1) ? string.Empty : rdr.GetString(1),
                        Rol = rdr.IsDBNull(2) ? string.Empty : rdr.GetString(2)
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
            var p = this.FindByName<Picker>("PckRol");
            var rol = p?.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(ad))
            {
                await DisplayAlert("Uyarý", "Ad giriniz.", "Tamam");
                return;
            }
            if (string.IsNullOrWhiteSpace(rol))
            {
                await DisplayAlert("Uyarý", "Rol seçiniz.", "Tamam");
                return;
            }

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                await conn.OpenAsync();

                if (_selected is null)
                {
                    const string insertSql = @"INSERT INTO Kisiler(Ad, Rol)
                                               VALUES(@ad, @rol);
                                               SELECT CAST(SCOPE_IDENTITY() AS int);";
                    using var cmd = new SqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@rol", rol);
                    var newIdObj = await cmd.ExecuteScalarAsync();
                    var newId = (newIdObj is int i) ? i : Convert.ToInt32(newIdObj);

                    Kisiler.Add(new KisiRow { Id = newId, Ad = ad, Rol = rol });
                    await DisplayAlert("Bilgi", "Kayýt eklendi.", "Tamam");
                }
                else
                {
                    const string updateSql = @"UPDATE Kisiler SET Ad=@ad, Rol=@rol WHERE Id=@id";
                    using var cmd = new SqlCommand(updateSql, conn);
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.Parameters.AddWithValue("@rol", rol);
                    cmd.Parameters.AddWithValue("@id", _selected.Id);
                    await cmd.ExecuteNonQueryAsync();

                    _selected.Ad = ad;
                    _selected.Rol = rol;
                    // CollectionView seçimi korur; görünümü güncellemek için resetleyelim:
                    var idx = Kisiler.IndexOf(_selected);
                    if (idx >= 0)
                    {
                        Kisiler.RemoveAt(idx);
                        Kisiler.Insert(idx, _selected);
                    }
                    await DisplayAlert("Bilgi", "Kayýt güncellendi.", "Tamam");
                }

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
                using var conn = new SqlConnection(ConnectionString);
                await conn.OpenAsync();

                const string delSql = "DELETE FROM Kisiler WHERE Id=@id";
                using var cmd = new SqlCommand(delSql, conn);
                cmd.Parameters.AddWithValue("@id", _selected.Id);
                await cmd.ExecuteNonQueryAsync();

                Kisiler.Remove(_selected);
                _selected = null;
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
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

        private async void BtnYenile_Clicked(object? sender, EventArgs e)
        {
            await YukleAsync();
        }

        private void KisilerView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            _selected = e.CurrentSelection?.Count > 0 ? e.CurrentSelection[0] as KisiRow : null;

            if (_selected is null)
            {
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                return;
            }

            BtnSil.IsEnabled = true;
            BtnKaydet.Text = "Güncelle";

            TxtAd.Text = _selected.Ad;

            var p = this.FindByName<Picker>("PckRol");
            if (p != null)
            {
                p.SelectedItem = _selected.Rol;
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
            TxtAd.Text = string.Empty;
            var p = this.FindByName<Picker>("PckRol");
            if (p != null) p.SelectedItem = null;
            KisilerView.SelectedItem = null;
        }

        private void SetBusy(bool isBusy)
        {
            Busy.IsVisible = isBusy;
            Busy.IsRunning = isBusy;
        }
    }

    // Fix for CS0229: Remove duplicate property definitions in KisiRow
    public class KisiRow
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }
}
