using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

using Microsoft.Data.SqlClient;
using Microsoft.Maui.Controls;
using MyBudgetMaui.Helpers;

namespace MyBudgetMaui.Pages
{
    public partial class BankaGirisPage : ContentPage
    {
        public ObservableCollection<BankaRow> Bankalar { get; } = new();
        private BankaRow? _selected;
        public ICommand GoHomeCommand { get; }
        public BankaGirisPage()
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
            Bankalar.Clear();
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string sql = "SELECT Id, BankaAdi FROM Bankalar ORDER BY BankaAdi";
                using var cmd = new SqlCommand(sql, conn);
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    Bankalar.Add(new BankaRow
                    {
                        Id = rdr.GetInt32(0),
                        BankaAdi = rdr.IsDBNull(1) ? string.Empty : rdr.GetString(1)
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
            var bankaAdi = TxtBankaAdi.Text?.Trim();

            if (string.IsNullOrWhiteSpace(bankaAdi))
            {
                await DisplayAlert("Uyarý", "Banka adý giriniz.", "Tamam");
                return;
            }

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                if (_selected is null)
                {
                    const string insertSql = @"INSERT INTO Bankalar(BankaAdi)
                                               VALUES(@adi);
                                               SELECT CAST(SCOPE_IDENTITY() AS int);";
                    using var cmd = new SqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@adi", bankaAdi);
                    var newIdObj = await cmd.ExecuteScalarAsync();
                    var newId = (newIdObj is int i) ? i : Convert.ToInt32(newIdObj);

                    Bankalar.Add(new BankaRow { Id = newId, BankaAdi = bankaAdi });
                    await DisplayAlert("Bilgi", "Kayýt eklendi.", "Tamam");
                }
                else
                {
                    const string updateSql = @"UPDATE Bankalar SET BankaAdi=@adi WHERE Id=@id";
                    using var cmd = new SqlCommand(updateSql, conn);
                    cmd.Parameters.AddWithValue("@adi", bankaAdi);
                    cmd.Parameters.AddWithValue("@id", _selected.Id);
                    await cmd.ExecuteNonQueryAsync();

                    _selected.BankaAdi = bankaAdi;
                    var idx = Bankalar.IndexOf(_selected);
                    if (idx >= 0)
                    {
                        Bankalar.RemoveAt(idx);
                        Bankalar.Insert(idx, _selected);
                    }
                    await DisplayAlert("Bilgi", "Kayýt güncellendi.", "Tamam");
                }

                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Unique constraint ihlali olursa (varsa)
                await DisplayAlert("Uyarý", "Ayný isimde banka zaten mevcut.", "Tamam");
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
                await DisplayAlert("Uyarý", "Silmek için listeden bir satýr seçin.", "Tamam");
                return;
            }

            var onay = await DisplayAlert("Onay", $"“{_selected.BankaAdi}” silinsin mi?", "Evet", "Hayýr");
            if (!onay) return;

            SetBusy(true);
            try
            {
                using var conn = new SqlConnection(AppConfig.ConnectionString);
                await conn.OpenAsync();

                const string delSql = "DELETE FROM Bankalar WHERE Id=@id";
                using var cmd = new SqlCommand(delSql, conn);
                cmd.Parameters.AddWithValue("@id", _selected.Id);
                await cmd.ExecuteNonQueryAsync();

                Bankalar.Remove(_selected);
                _selected = null;
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                TemizleForm();
            }
            catch (SqlException ex) when (ex.Number == 547) // FK violation
            {
                await DisplayAlert("Uyarý", "Bu bankaya baðlý kredi kartlarý olduðu için silinemez.", "Tamam");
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

        private void BankalarView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            _selected = e.CurrentSelection?.Count > 0 ? e.CurrentSelection[0] as BankaRow : null;

            if (_selected is null)
            {
                BtnSil.IsEnabled = false;
                BtnKaydet.Text = "Ekle";
                return;
            }

            BtnSil.IsEnabled = true;
            BtnKaydet.Text = "Güncelle";

            TxtBankaAdi.Text = _selected.BankaAdi;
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
            TxtBankaAdi.Text = string.Empty;
            BankalarView.SelectedItem = null;
        }

        private void SetBusy(bool isBusy)
        {
            Busy.IsVisible = isBusy;
            Busy.IsRunning = isBusy;
        }
    }

    public class BankaRow
    {
        public int Id { get; set; }
        public string BankaAdi { get; set; } = string.Empty;
    }
}
