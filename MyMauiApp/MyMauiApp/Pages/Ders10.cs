using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMauiApp.Pages;

public partial class Ders10 : FmgLibContentPage
{
    public override void Build()
    {
        this
             .Content(
                 new VerticalStackLayout()
                  .Center()
                     .Children(
                     new Frame()
                     .Margin(10)
                     .BorderColor(White)
                     .CornerRadius(100)
                     .SizeRequest(200)
                     .IsClippedToBounds(true)
                     .Center()
                     .Content(
                            new Image()
                            .Source("dotnet_bot.png")
                            .SizeRequest(200)
                            .Aspect(Aspect.AspectFill)
                            .Margin(-20)
                     
                            )
                     
                     
                     )



             );



    }
}
