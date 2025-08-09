using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Maui.Controls.Shapes;

namespace MyMauiApp.Pages;

public partial class Ders9 : FmgLibContentPage
{
    public override void Build()
    {
        this.ShellNavBarIsVisible(true)
            .Content(

              new VerticalStackLayout()
                .Center()
                .Children(
                    new Border()
                    .Stroke(Red)
                    .StrokeShape(new RoundRectangle().CornerRadius(40, 0, 0, 40))
                    .StrokeThickness(4)                   
                    .Background("#2B0B98".ToColor())
                    .Padding(16,8)
                    .Content(
                        new Label()
                        .Text(".Net MAUI")
                        .TextColor(White)
                        .FontAttributes(Bold)
                        .FontSize(18)
                    )




                )
                
            );
    }
}
