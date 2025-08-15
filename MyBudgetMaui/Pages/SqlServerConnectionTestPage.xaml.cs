using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Data.SqlClient;

namespace MyBudgetMaui.Pages
{
    public partial class SqlServerConnectionTestPage : ContentPage
    {
        public ObservableCollection<KisiRow> Kisiler { get; } = new();

        private const string ConnectionString =
            "Server=192.168.1.14;Database=Budget;User Id=vs;Password=Vs9821!;TrustServerCertificate=True;";

        private KisiRow? _selected;

        public SqlServerConnectionTestPage()
        {
            InitializeComponent();
            BindingContext = this;
            SetStatus(false, "CanConnectAsync: -");
        }

        private async void BtnRun_Clicked(object sender, EventArgs e) => await TestAndLoadAsync();

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await TestAndLoadAsync();
        }

        private async Task TestAndLoadAsync()
        {
            Busy(true);
            Kisiler.Clear();

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                await conn.OpenAsync();

                SetStatus(true, "CanConnectAsync: OK");

                const string sql = "SELECT Id, Ad, Rol FROM Kisiler ORDER BY Ad";
                using var cmd = new SqlCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Kisiler.Add(new KisiRow
                    {
                        Id = reader.GetInt32(0),
                        Ad = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Rol = reader.IsDBNull(2) ? string.Empty : reader.GetString(2)
                    });
                }
            }
            catch (Exception ex)
            {
                SetStatus(false, $"CanConnectAsync: FAIL - {ex.Message}");
            }
            finally
            {
                Busy(false);
            }
        }

        private async void BtnAdd_Clicked(object? sender, EventArgs e)
        {
            var ad = TxtAd.Text?.Trim();
            var pckRol = this.FindByName<Picker>("PckRol");
            var rol = PckRol.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(ad))
            {
                await DisplayAlert("Uyarı", "Lütfen bir ad girin.", "Tamam");
                return;
            }
            if (string.IsNullOrWhiteSpace(rol))
            {
                await DisplayAlert("Uyarı", "Lütfen bir rol seçin.", "Tamam");
                return;
            }

            try
            {
                using var conn = new SqlConnection(ConnectionString);
                await conn.OpenAsync();

                const string insertSql = @"INSERT INTO Kisiler(Ad, Rol)
                                           VALUES(@ad, @rol);
                                           SELECT CAST(SCOPE_IDENTITY() AS int);";
                using var cmd = new SqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("@ad", ad);
                cmd.Parameters.AddWithValue("@rol", rol);

                var newIdObj = await cmd.ExecuteScalarAsync();
                var newId = (newIdObj is int i) ? i : Convert.ToInt32(newIdObj);

                Kisiler.Add(new KisiRow { Id = newId, Ad = ad, Rol = rol });
                TxtAd.Text = string.Empty;
                PckRol.SelectedItem = null;

                await DisplayAlert("Bilgi", "Kişi eklendi.", "Tamam");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
        }

        private async void BtnDelete_Clicked(object? sender, EventArgs e)
        {
            if (_selected is null)
            {
                await DisplayAlert("Uyarı", "Silmek için bir kayıt seçin.", "Tamam");
                return;
            }

            var confirm = await DisplayAlert("Onay", $"“{_selected.Ad}” silinsin mi?", "Evet", "Hayır");
            if (!confirm) return;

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
                BtnDelete.IsEnabled = false;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
        }

        private void PeopleView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            _selected = e.CurrentSelection?.Count > 0 ? e.CurrentSelection[0] as KisiRow : null;
            BtnDelete.IsEnabled = _selected != null;
        }

        private void SetStatus(bool ok, string text)
        {
            LblStatus.Text = text;
            LblStatusIcon.Text = ok ? "✅" : "❌";
        }

        private void Busy(bool isBusy)
        {
            BusyIndicator.IsRunning = isBusy;
            BusyIndicator.IsVisible = isBusy;
            BtnRun.IsEnabled = !isBusy;
        }
    }

  /*  public class KisiRow
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }*/
}
