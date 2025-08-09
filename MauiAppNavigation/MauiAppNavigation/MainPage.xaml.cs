using MauiAppNavigation.ViewModels;

namespace MauiAppNavigation
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();

            BindingContext = new MainViewModel(Navigation);
        }

        
    }

}
