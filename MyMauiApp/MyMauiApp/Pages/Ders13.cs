using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace MyMauiApp.Pages;

public partial class Ders13 : FmgLibContentPage
{
   Label label;
    public override void Build()
    { 
        this.Content(
            new VerticalStackLayout()
            .Center()
            .Padding(20)
            .Children(
                new Label()
                .Assign(out label),
            new DatePicker()
            .MinimumDate(DateTime.Now)
            .MaximumDate(DateTime.Now.AddMonths(4)),
            new TimePicker()
            .Time(new TimeSpan(4,15,00)),
            new Picker()
            .Title("Example")
            .ItemsSource(new List<string>()
            {
                "Cat","Dog","Elephant","Snake"
            })
                .OnSelectedIndexChanged((sender, e) =>
                {
                    var picker = sender as Picker;
                    var temp =picker.Items[picker.SelectedIndex];
                })
          

            )

        );
    }
}
