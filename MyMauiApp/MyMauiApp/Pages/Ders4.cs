using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMauiApp.Pages;

public partial class Ders4 : FmgLibContentPage
{
    public override void Build()
    {
        this.ShellNavBarIsVisible(false)
            .IconImageSource("dotnet_bot.png")
          .Title("Ders 4")
          .NavigationPageHasNavigationBar(true)
          .NavigationPageBackButtonTitle("Deneme")
          
         .Content(
            new VerticalStackLayout()
            .Center()
            .Spacing(20)
            .Children(
                new Editor()
                     .Placeholder("User Name")
                     .SizeRequest(250, 60)
                     .MaxLength(100)


             ,
              new Image()
               .Source(
                 new UriImageSource()
                   .Uri(new Uri("https://aka.ms/campus.jpg"))
                   .CacheValidity(new TimeSpan(10, 10, 10))
               )
               .WidthRequest(200)
               .HeightRequest(100)
            //.Aspect(Aspect.AspectFit)
            )
         );
        NavigationPage.SetHasBackButton(this, true);
    }
}
