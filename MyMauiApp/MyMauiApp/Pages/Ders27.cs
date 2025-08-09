using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

using FmgLib.MauiMarkup;

using Microsoft.Maui.Controls.PlatformConfiguration.GTKSpecific;
using Microsoft.Maui.Layouts;

namespace MyMauiApp.Pages;

public partial class Ders27 : ContentPage, IFmgLibHotReload
{

    public Ders27()
    {
      this.InitializeHotReload();
    }

    public void Build()
    {
        this
         .Content(
             new VerticalStackLayout()
             .Center()
             .Spacing(10)
             .Children(
                  new Label()
              .Text("Content Page")
              .Center()
              .TextColor(Red)
              .FontAttributes(Bold)
              .FontSize(30),
                 new Label()
              .Text("Content Page")
              .Center()
              .TextColor(Black)
              .FontAttributes(Bold)
              .FontSize(30)

             )

         );


    }
}
