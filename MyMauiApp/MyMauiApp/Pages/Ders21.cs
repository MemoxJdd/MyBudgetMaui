using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

namespace MyMauiApp.Pages;



public partial class Ders21 : FmgLibContentPage
{  
    public Ders21()
    {
        BindingContext = this;
    }
    public override void Build()
    {
       this
         .Content(
           new Border()
          // .SizeRequest(350,150)
           .Margin(20)
           .Stroke(Red)
           .StrokeThickness(4)
           .Content(
                new StackLayout()
            .Margin(20)
            .Orientation(StackOrientation.Vertical)
            .Spacing(10)
            .CenterHorizontal()
            .Children(
                new Label()
                .Text("En Üst"),
                new Label()
                .Text("2.sıra"),
                new Label()
                .Text("3.sıra"),
                new Label()
                .Text("4.sıra")

            )


           )

           

         );

    }
   
}
