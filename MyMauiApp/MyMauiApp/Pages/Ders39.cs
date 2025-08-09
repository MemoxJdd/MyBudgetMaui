using FmgLib.MauiMarkup;

namespace MyMauiApp.Pages;

public class Ders39 : ContentPage, IFmgLibHotReload
{
    public Ders39()
    {
        this.InitializeHotReload();
    }
    public void Build()
    {
        this
        .Title("Ders39")
        .Content(
            new Grid()
            .RowDefinitions(e=>e.Star().Star())
            .Center()
            .Children(
                new Label()
                .Text(".NET MAUI!")
                .FontSize(30)
                .FontAttributes(Bold)
                .Shadow(
                    new Shadow()
                    .Brush(Red)
                    .Opacity(0.7f)
                    .Radius(10)
                    .Offset(new Point(10,10))
                ),

                new Image()
                .Source("dotnet_bot.png")
                .Row(1)
                .SizeRequest(200,100)
                .Shadow(
                    new Shadow()
                    .Brush(Blue)
                    .Opacity(0.7f)
                    .Radius(20)
                    .Offset(new Point(15, 15))
                )

            )
        );
    }
}