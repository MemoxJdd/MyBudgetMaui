using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

using Microsoft.Maui.Controls.PlatformConfiguration.GTKSpecific;
using Microsoft.Maui.Layouts;

namespace MyMauiApp.Pages;

public partial class Ders24 : FmgLibContentPage
{  
    public Ders24()
    {
        BindingContext = this;
    }
    public override void Build()
    {
       this
         .Content(
           new FlexLayout()
           .Direction(FlexDirection.Column)
           .JustifyContent(FlexJustify.Center)
           .AlignItems(FlexAlignItems.Center)
                .Children(
                    new Label()
                    .Text( "1.Label"  )
                    .FontSize(30),
                    new Label()
                    .Text( "2.Label"  )
                    .FontSize(30),
                    new Image()
                    .Source("baboon")
                    .FlexAlignSelf(FlexAlignSelf.Center)
                   .SizeRequest(200),
                    new Label()
                    .Text( "3.Label"  )
                   // .FlexBasis(new FlexBasis(1,true))
                    .FontSize(30),
                    new Label()
                    .Text( "4.Label"  )
                    .FontSize(30)
               
               
               
                )

         );

    }
   
}
