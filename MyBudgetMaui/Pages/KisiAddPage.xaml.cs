using MyBudgetMaui.ViewModels;

namespace MyBudgetMaui.Pages;

public partial class KisiAddPage : ContentPage
{
    public KisiAddPage(KisiAddViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
