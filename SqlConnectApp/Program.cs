using System;

using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string server = "192.168.1.14,1433"; // Sunucu IP ve port
        string database = "Budget";
        string username = "vs";
        string password = "Vs9821!"; // Sadece şifre, başka metin eklenmeyecek

        // SSL hatasını önlemek için TrustServerCertificate ekledik
        string connectionString =
            $"Server={server};Database={database};User Id={username};Password={password};TrustServerCertificate=True;";

        try
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                Console.WriteLine("✅ Bağlantı başarılı!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Bağlantı başarısız: " + ex.Message);
        }
    }
}
