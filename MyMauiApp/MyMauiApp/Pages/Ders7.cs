using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMauiApp.Pages;


public partial class Ders7 : FmgLibContentPage
{
    public override void Build()
    {

        this.Title("Ders 7")
            .IconImageSource("dotnet_bot.png")
            .Content(
             new HorizontalStackLayout()
            .Center()           
            .Children(

                new CheckBox()
                .IsChecked(false)
                .Color(Red)
                .OnCheckedChanged((sender, e) =>
                {
                    var text = (sender as CheckBox).IsChecked.ToString();

                }),
                new Label()
                .Text("Beni Hatırla")
                .TextCenter()


            )


        );

    }
}
