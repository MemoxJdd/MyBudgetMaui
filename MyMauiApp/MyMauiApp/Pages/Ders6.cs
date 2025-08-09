using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FmgLib.MauiMarkup;

namespace MyMauiApp.Pages;

public partial class Ders6 : FmgLibContentPage
{
    public override void Build()
    {

        this
            .Title("Ders 6")
            .IconImageSource("dotnet_bot.png")
            .Content(
             new StackLayout()
            .Center()
            .Spacing(10)
            .Children(

                new ActivityIndicator()
                .IsRunning(true)
                .Color(Green)
                .SizeRequest(100)
                .OnLoaded(async (sender,e)=> {
                    var aI = sender as ActivityIndicator;
                   await Task.Delay(3000);
                    aI.IsRunning = false;
                
                })




                )


            );
      
    }
}
