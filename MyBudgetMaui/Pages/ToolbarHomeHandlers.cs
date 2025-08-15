using System;

using Microsoft.Maui.Controls;

namespace MyBudgetMaui.Pages
{
    // Ortak dönüş mantığı
    internal static class _GoHome
    {
        public static async Task Run(Page page)
        {
            if (page?.Navigation?.NavigationStack?.Count > 1)
            {
                await page.Navigation.PopToRootAsync();
                return;
            }

            if (Application.Current.MainPage is NavigationPage nav &&
                nav.Navigation.NavigationStack.Count > 1)
            {
                await nav.PopToRootAsync();
                return;
            }

            Application.Current.MainPage =
                new NavigationPage(new AnaMenuPage());
        }
    }

    // Her sayfa için partial + aynı handler
    public partial class BankaGirisPage : ContentPage
    {
        private async void ToolbarHome_Clicked(object sender, EventArgs e)
            => await _GoHome.Run(this);
    }

    public partial class KategoriGirisPage : ContentPage
    {
        private async void ToolbarHome_Clicked(object sender, EventArgs e)
            => await _GoHome.Run(this);
    }

    public partial class KisiAddPage : ContentPage
    {
        private async void ToolbarHome_Clicked(object sender, EventArgs e)
            => await _GoHome.Run(this);
    }

    public partial class KisiKartGirisPage : ContentPage
    {
        private async void ToolbarHome_Clicked(object sender, EventArgs e)
            => await _GoHome.Run(this);
    }

    public partial class KrediKartiGirisPage : ContentPage
    {
        private async void ToolbarHome_Clicked(object sender, EventArgs e)
            => await _GoHome.Run(this);
    }

    public partial class MarketGirisPage : ContentPage
    {
        private async void ToolbarHome_Clicked(object sender, EventArgs e)
            => await _GoHome.Run(this);
    }

    public partial class TaksitlerPage : ContentPage
    {
        private async void ToolbarHome_Clicked(object sender, EventArgs e)
            => await _GoHome.Run(this);
    }
}
