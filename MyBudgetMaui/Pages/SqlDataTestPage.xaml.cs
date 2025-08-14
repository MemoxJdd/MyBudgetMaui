using Microsoft.Maui.Controls;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;

namespace MyBudgetMaui.Pages
{
    public partial class SqlDataTestPage : ContentPage
    {
        public ObservableCollection<string> KisilerListesi { get; set; } = new();

        public SqlDataTestPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private async void BtnLoadData_Clicked(object sender, EventArgs e)
        {
            KisilerListesi.Clear();
            string connectionString = "Server=192.168.1.14;Database=BudgetDb;User Id=vs;Password=Vs9821!;TrustServerCertificate=True;";

            try
            {
                using var conn = new SqlConnection(connectionString);
                await conn.OpenAsync();

                string query = "SELECT Ad FROM Kisiler";
                using var cmd = new SqlCommand(query, conn);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    KisilerListesi.Add(reader.GetString(0));
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
        }
    }
}
