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
            "Server=192.168.1.14;Database=BudgetDb;User Id=vs;Password=Vs9821!;TrustServerCertificate=True;";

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

                const string sql = "SELECT Id, Ad FROM Kisiler ORDER BY Ad";
                using var cmd = new SqlCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Kisiler.Add(new KisiRow
                    {
                        Id = reader.GetInt32(0),
                        Ad = reader.IsDBNull(1) ? string.Empty : reader.GetString(1)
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

        private void SetStatus(bool ok, string text)
        {
            LblStatus.Text = text;
            LblStatusIcon.Text = ok ? "✅" : "❌"; // Emoji’yi Label ile gösteriyoruz
        }

        private void Busy(bool isBusy)
        {
            BusyIndicator.IsRunning = isBusy;
            BusyIndicator.IsVisible = isBusy;
            BtnRun.IsEnabled = !isBusy;
        }
    }

    public class KisiRow
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
    }
}
