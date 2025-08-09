using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMauiApp.Pages;

public partial class Ders8 : FmgLibContentPage
{
    public override void Build()
    {
        this.Title("Ders 8")
            .IconImageSource("dotnet_bot.png")
            .Content(
             
              new HorizontalStackLayout()
                    .Center()
                    .Spacing(3)
                  .Children(
                  new Label().Text("Animals").TextCenter(),

                     new RadioButton()
                     .GroupName("Animals")
                     .Content("Cat")
                     .IsChecked(true)
                     .OnCheckedChanged((sender, e) =>
                     {
                         var temp = (sender as RadioButton).IsChecked.ToString();
                     }),
                     new RadioButton()
                     .GroupName("Animals")
                     .Content("Dog"),                    
                     new RadioButton()
                     .GroupName("Animals")
                     .Content("Monkey")

                  )



            );
       

    }
}
