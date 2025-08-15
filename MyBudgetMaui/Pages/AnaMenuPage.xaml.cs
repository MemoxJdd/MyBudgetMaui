using System;

using Microsoft.Maui.Controls;

namespace MyBudgetMaui.Pages
{
    public partial class AnaMenuPage : ContentPage
    {
        public AnaMenuPage()
        {
            InitializeComponent();
        }

        private async void BtnSqlTest_Clicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new SqlServerConnectionTestPage());

        private async void BtnKisiler_Clicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new KisiKartGirisPage());

        private async void BtnBankalar_Clicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new BankaGirisPage());

        private async void BtnKartlar_Clicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new KrediKartiGirisPage());

        private async void BtnHarcamalar_Clicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new HarcamaGirisPage());

        private async void BtnOdemeler_Clicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new OdemelerPage());

        private async void BtnKategoriler_Clicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new KategoriGirisPage());

        private async void BtnTaksitler_Clicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new TaksitlerPage());

        private async void BtnRaporlar_Clicked(object sender, EventArgs e)
            => await DisplayAlert("Bilgi", "Raporlar yakýnda.", "Tamam");

        private async void BtnAyarlar_Clicked(object sender, EventArgs e)
            => await DisplayAlert("Bilgi", "Ayarlar yakýnda.", "Tamam");

        private async void BtnMarketler_Clicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new MarketGirisPage());
        private async void BtnKartEkstre_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new KartEkstresiPage());

        }
    }
}
