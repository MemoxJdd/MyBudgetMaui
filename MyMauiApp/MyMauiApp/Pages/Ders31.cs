using FmgLib.MauiMarkup;

namespace MyMauiApp.Pages;

public class Ders31 : ContentPage, IFmgLibHotReload
{
    public Ders31()
    {
        this.InitializeHotReload();
    }

    public void Build()
    {
        this
        .Title("Ders31")
        .Content(
            new VerticalStackLayout()
            .Children(
                new Label()
                .Text("Welcome to .NET MAUI!")
                .Center()
            )
        );
    }
}