using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;



namespace MyMauiApp.Pages;

public partial class Ders12 : FmgLibContentPage
{
    public override void Build()
    {
        Label label, displayLabel = new Label(); // Initialize displayLabel
        _ = this.Content(
            new VerticalStackLayout()
            .CenterVertical()
            .Children(
                new Label()
                .Assign(out label)
                .Text("Rotating Text")
                .Center()
                .Padding(50)
                ,
            new Slider()
                .WidthRequest(300)
                .Maximum(360)
                .OnValueChanged((sender, e) =>
                {
                    double value = e.NewValue;
                        label.Rotation = value;               
                  
                        displayLabel.Text = $"The Slider value is {value}";
                    }
                
                ),
            displayLabel // Use the initialized displayLabel
            .Text("0")
            .WidthRequest(300)
            .Center()
            )
        );
    }
}
