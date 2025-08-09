using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

using FmgLib.MauiMarkup;

using Microsoft.Maui.Controls.PlatformConfiguration.GTKSpecific;
using Microsoft.Maui.Layouts;

namespace MyMauiApp.Pages;

public partial class Ders28 : FlyoutPage, IFmgLibHotReload
{
    public Ders28()
    {
        this.InitializeHotReload();
            
    }

    public void Build()
    {
        this
        .Flyout(
            new ContentPage()
            .Padding(20)
            .Title("Menu")
            .Content(
                new VerticalStackLayout()
                 .Spacing(20)
                 .Children(
                    new Label().Text("Menü Başlık").FontAttributes(Bold).FontSize(20),
                    new Button().Text("Ders 4").OnClicked(OnClickedButton),
                    new Button().Text("Ders 5").OnClicked(OnClickedButton)

                 )
            )
        )
        .Detail(
            new Microsoft.Maui.Controls.NavigationPage(new ContentPage()
            .Title("Ders 3")
            .Content(
                new Label()
                .Text("HoşGeldiniz")
                .FontAttributes(Bold)
                .TextColor(Blue)
                .Center
            ))
        );
    }

    private void OnClickedButton(object? sender, EventArgs e)
    {
        var btn = sender as Button;
        NavigateTo(btn.Text);
    }

    private void NavigateTo(string page)
    {
        if (page == "Ders 4")
        {
            this.Detail(new Microsoft.Maui.Controls.NavigationPage(new Ders4()));
        }
        else if (page == "Ders 5")
        {
            this.Detail(new Microsoft.Maui.Controls.NavigationPage(new Ders5()));
        }
        this.IsPresented = false;
    }

}
