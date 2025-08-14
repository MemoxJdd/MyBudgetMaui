using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MyBudgetMaui.Data; // BudgetContext burada
using MyBudgetMaui.Pages; // DbTestPage burada
namespace MyBudgetMaui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>();

            // --- SQL Server connection string ---
            // SQLEXPRESS'i 1433'e sabitlediğin için IP,Port şeklinde bağlanıyoruz.
            // Android/iOS cihazdan bağlanıyorsan cihazın aynı LAN'da olduğundan emin ol.
            var server = "192.168.1.14,1433";
            var database = "Budget";
            var user = "vs";
            var password = "Vs9821!";

            var connectionString =
                $"Server={server};Database={database};User Id={user};Password={password};" +
                $"TrustServerCertificate=True;Encrypt=True;"; // geliştirme için yeterli

            builder.Services.AddDbContext<BudgetContext>(opt =>
                opt.UseSqlServer(connectionString, sql =>
                {
                    // kısa kesintilerde otomatik yeniden dene
                    sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(5), null);
                }));
            builder.Services.AddTransient<DbTestPage>(); // <-- mutlaka kaydet
            builder.UseMauiApp<App>();                  // <-- App DI ile oluşturulacak
            // örnek: DbContext kullanan servislerini burada kaydet
            // builder.Services.AddTransient<KisiService>();

            return builder.Build();
        }
    }
}
