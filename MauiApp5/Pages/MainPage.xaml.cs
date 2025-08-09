using MauiApp5.Models;
using MauiApp5.PageModels;

namespace MauiApp5.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}