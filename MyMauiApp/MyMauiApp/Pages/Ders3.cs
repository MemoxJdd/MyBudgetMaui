using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMauiApp.Pages;

public partial class Ders3 : FmgLibContentPage
{
    public override void Build()
    {
        this.Content(
            new VerticalStackLayout()
            .Center()
            .Spacing(20)
            .Children(
                new Entry()
                     .Placeholder("User Name")
                     .SizeRequest(250, 30)
                     .ClearButtonVisibility(ClearButtonVisibility.WhileEditing)
                     .OnCompleted((sender, e) =>
                        {
                            string text = ((Entry)sender).Text;

                        }
                     ),

                new Entry()
                     .Placeholder("Email")
                     .SizeRequest(250, 30)
                     .ClearButtonVisibility(ClearButtonVisibility.WhileEditing)
                     .Keyboard(Keyboard.Email)
                     .TextTransform(TextTransform.Lowercase)
                     ,

                new Entry()
                     .Placeholder("Password")
                     .SizeRequest(250, 30)
                     .IsPassword(true)
                     .Keyboard(Keyboard.Numeric)
                     ,

                 new Button()
                     .Text("Click")
                     .SizeRequest(100, 50)
                     .CenterHorizontal()
                     .CenterVertical()
                     .BorderWidth(3)
                     .BorderColor(Red)
                     .CornerRadius(20),

                 new Label()





            )



        );
    }
}
