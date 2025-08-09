using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

using Microsoft.Maui.Controls.PlatformConfiguration.GTKSpecific;

namespace MyMauiApp.Pages;

public partial class Ders23 : FmgLibContentPage
{  
    public Ders23()
    {
        BindingContext = this;
    }
    public override void Build()
    {
       this
         .Content(
             new Grid()

             .RowDefinitions(e=>e.Star(33).Star(33).Star(33))
             .ColumnDefinitions(e=>e.Star(33).Star(33).Star(33))
             .Margin(10)
             .Spacing(5)
            // .ColumnSpacing(5)
           //  .RowSpacing(5)
             .Children(
                 new Microsoft.Maui.Controls.BoxView()
                 .Color(Red)
                 .Row(0)
                 .Column(0),
                new Microsoft.Maui.Controls.BoxView()
                 .Color(Blue)
                 .Row(1)
                 .Column(0),
                 new Microsoft.Maui.Controls.BoxView()
                 .Color(Green)
                 .Row(2)
                 .Column(0),
                  new Microsoft.Maui.Controls.BoxView()
                 .Color(Green)
                 .Row(0)
                 .Column(1),
                 new Microsoft.Maui.Controls.BoxView()
                 .Color(Red)
                 .Row(1)
                 .Column(1),
                  new Microsoft.Maui.Controls.BoxView()
                 .Color(Blue)
                 .Row(2)
                 .Column(1),
                 new Microsoft.Maui.Controls.BoxView()
                 .Color(Red)
                 .Row(0)
                 .Column(2),
                 new Microsoft.Maui.Controls.BoxView()
                 .Color(Blue)
                 .Row(1)
                 .Column(2),
                  new Microsoft.Maui.Controls.BoxView()
                 .Color(Green)
                 .Row(2)
                 .Column(2)




             )

         );

    }
   
}
