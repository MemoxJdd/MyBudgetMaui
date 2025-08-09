using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMauiApp.Pages;

public partial class Ders5 : FmgLibContentPage
{
    ProgressBar progressBar;
    public override void Build()
    {
        this
            .Title("Ders 5")
        .IconImageSource("dotnet_bot.png")
        .Content(
            new VerticalStackLayout()
            .Center()
            .Spacing(10)
            .Children(               
                new ProgressBar()
                 .Assign(out progressBar)
                .SizeRequest(300,40)
                .Progress(.43)
                .ProgressColor(Green),
                
              new Button()  
              .Text("+")
              .FontAttributes(Bold)
              .OnClicked(async ( sender,e)=>
              {
                  // progressBar.Progress += .1;
                  await progressBar.ProgressTo(1, 1000, Easing.Linear);
              }),

               new Button()
              .Text("-")
              .FontAttributes(Bold)
              .OnClicked(async (sender, e) =>
              {
                  //progressBar.Progress -= .1;
                  await progressBar.ProgressTo(0, 1000, Easing.Linear);

              })


            )    
                
                     
            
            
            
        );
    }
}
