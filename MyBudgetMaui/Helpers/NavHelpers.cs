using System.Threading.Tasks;

using Microsoft.Maui.Controls;

namespace MyBudgetMaui.Helpers
{
    public static class NavHelpers
    {
        public static async Task GoHome(Page page)
        {
            // Güvenli dönüş: Navigation yoksa da çökmeyecek
            if (page?.Navigation?.NavigationStack?.Count > 1)
            {
                await page.Navigation.PopToRootAsync();
                return;
            }

            if (Application.Current.MainPage is NavigationPage nav &&
                nav.Navigation.NavigationStack.Count > 1)
            {
                await nav.Navigation.PopToRootAsync();
                return;
            }

            // Stack yoksa ana sayfayı yeniden kur
            Application.Current.MainPage =
                new NavigationPage(new MyBudgetMaui.Pages.AnaMenuPage());
        }
    }
}
