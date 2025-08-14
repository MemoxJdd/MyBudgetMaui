// Pages/DbTestPage.cs
using Microsoft.EntityFrameworkCore;

using MyBudgetMaui.Data;

namespace MyBudgetMaui.Pages;

public class DbTestPage : ContentPage
{
    private readonly BudgetContext _ctx;
    private readonly Label _status = new() { Text = "Testing...", Margin = 16 };

    public DbTestPage(BudgetContext ctx)
    {
        _ctx = ctx;
        Content = new StackLayout
        {
            Children =
            {
                new Label { Text = "SQL Server Connection Test", FontSize = 20, Margin = 16 },
                _status,
                new Button
                {
                    Text = "Run Test Again",
                    Command = new Command(async () => await RunTest())
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RunTest();
    }

    private async Task RunTest()
    {
        try
        {
            var ok = await _ctx.Database.CanConnectAsync();
            _status.Text = ok ? "✅ CanConnectAsync: OK" : "❌ CanConnectAsync: FAIL";

            // Örnek sorgu (tablo adını kendi projene göre düzenle)
            // var kisiSayisi = await _ctx.Kisiler.CountAsync();
            // _status.Text += $"\nKisi sayısı: {kisiSayisi}";
        }
        catch (Exception ex)
        {
            _status.Text = "❌ Hata: " + ex.Message;
        }
    }
}
