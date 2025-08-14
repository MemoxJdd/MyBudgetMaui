using System.Windows.Input;

using MyBudgetMaui.Data;
using MyBudgetMaui.Data.Entities;

namespace MyBudgetMaui.ViewModels;

public class KisiAddViewModel : BindableObject
{
    private readonly BudgetContext _ctx;

    public KisiAddViewModel(BudgetContext ctx)
    {
        _ctx = ctx;
        SaveCommand = new Command(async () => await SaveAsync());
    }

    private string _ad = string.Empty;
    public string Ad { get => _ad; set { _ad = value; OnPropertyChanged(); } }

    private string? _rol;
    public string? Rol { get => _rol; set { _rol = value; OnPropertyChanged(); } }

    private bool _aktif = true;
    public bool Aktif { get => _aktif; set { _aktif = value; OnPropertyChanged(); } }

    public ICommand SaveCommand { get; }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Ad))
        {
            await App.Current.MainPage.DisplayAlert("Uyarı", "Ad zorunlu.", "Tamam");
            return;
        }

        /* _ctx.Kisiler.Add(new Kisi { Ad = Ad.Trim(), Rol = Rol?.Trim(), Aktif = Aktif });
         await _ctx.SaveChangesAsync();

         await App.Current.MainPage.DisplayAlert("Bilgi", "Kayıt eklendi.", "Tamam");
         Ad = string.Empty; Rol = null; Aktif = true;*/
        try
        {
            _ctx.Kisiler.Add(new Kisi { Ad = Ad.Trim(), Rol = Rol?.Trim(), Aktif = Aktif });
            await _ctx.SaveChangesAsync();
            await App.Current.MainPage.DisplayAlert("Bilgi", "Kişi kaydedildi.", "Tamam");
        }
        catch (Npgsql.PostgresException ex)
        {
            await App.Current.MainPage.DisplayAlert("DB Hatası",
                $"{ex.SqlState} - {ex.MessageText}", "Tamam");
        }

    }
}
