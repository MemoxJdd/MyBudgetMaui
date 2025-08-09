using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

namespace MyMauiApp.Pages;

public partial class Ders19 : FmgLibContentPage
{  
    public Ders19()
    {
        BindingContext = this;
    }
    public override void Build()
    {
        this
            .Content(
            new TableView()
                .Intent(TableIntent.Menu)
                .HasUnevenRows(true)
                 .Root(
                       new TableSection("Chapters")
                       {
                            new TextCell()
                            .Text("1.Introduction to .NET MAUI")
                            .Detail("Learn About .NET MAUI and What it Provides"),
                             new TextCell()
                            .Text("2.Introduction to .NET MAUI")
                            .Detail("Learn About .NET MAUI and What it Provides")
                       },
                        new TableSection("Menu")
                       {
                            new ImageCell()
                            .ImageSource("baboon.png")
                            .Text("1.Introduction to .NET MAUI")
                            .Detail("Learn About .NET MAUI and What it Provides"),
                             new ImageCell()
                            .ImageSource("bluemonkey.png")
                            .Text("2.Introduction to .NET MAUI")
                            .Detail("Learn About .NET MAUI and What it Provides")                          
                       },
                         new TableSection("Settings")
                         {
                            new SwitchCell()
                            .Text("Dark Theme")
                            .On(true)
                         },
                          new TableSection("Entry")
                          {
                            new EntryCell()
                            .Label("UserName:")
                            .Placeholder(" UserName"),
                            new EntryCell()
                            .Placeholder(" Password")
                            .Label("Password:")
                          },
                          new TableSection("Silent")
                          {
                              new ViewCell()
                               .View(
                                   new Grid()
                                   .RowDefinitions(e=>e.Auto().Auto())
                                   .ColumnDefinitions(e=>e.Star(5).Star(5))
                                   .Children(
                                     new Label()
                                     .Text("Vibrate")
                                     .Margin(10,10,0,0),
                                         new Microsoft.Maui.Controls.Switch()
                                         .Column(1)
                                         .AlignRight(),
                                         new Slider()
                                         .Minimum(0)
                                         .Maximum(10)
                                         .Value(3)
                                         .Margin(5)
                                         .Row(1)
                                         .ColumnSpan(2)
                                   )
                               )
                          }
                 )

            );
    }

   
}

