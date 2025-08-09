using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace MyMauiApp.Pages;

public partial class Ders14 : FmgLibContentPage
{
    public override void Build()
    {
        this.Content(
            new RefreshView()
            .RefreshColor(Red)
            .Content(
                new ScrollView()
                .Margin(20)
                .Content(
                     new VerticalStackLayout()
                        .Center()
                          .Padding(20)
                         .Children(
                          new Label()
                         .Text("-Bu dönemin en hassas konusu kamuoyu desteğidir. Bu nedenle ."),
                          new Label()
                         .Text("-Bu dönemin en hassas konusu kamuoyu desteğidir. Bu nedenle ."),
                           new Label()
                         .Text("-Bu dönemin en hassas konusu kamuoyu desteğidir. Bu nedenle ."),
                          new Label()
                         .Text("-Bu dönemin en hassas konusu kamuoyu desteğidir. Bu nedenle ."),
                          new Label()
                         .Text("-Bu dönemin en hassas konusu kamuoyu desteğidir. Bu nedenle .")
                         )
                )
            )
        );
    }
}
