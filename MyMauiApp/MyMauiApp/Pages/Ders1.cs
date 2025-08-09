using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMauiApp.Pages;

    public partial class Ders1 : FmgLibContentPage
    {
        public override void Build()
        {
            this.Content(

                new Button()
                .Text("Click")
                .SizeRequest(100, 100)
                .CenterHorizontal()
                .CenterVertical()
                .BorderWidth(3)
                .BorderColor(Red)
                .CornerRadius(50)
                //.OnClicked(BtnClicked())

            );


        }              
         private void BtnClicked(object sender, EventArgs e)
         {
                 var button = sender as Button;
                     button.TextColor = Blue;
         }



    }


