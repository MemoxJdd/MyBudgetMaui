using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

namespace MyMauiApp.Pages;



public partial class Ders22 : FmgLibContentPage
{  
    public Ders22()
    {
        BindingContext = this;
    }
    public override void Build()
    {
       this
         .Content(
            new VerticalStackLayout()
            .Spacing(10)
            .Center()
            .Children(
                new HorizontalStackLayout()
                .Spacing(10)
                 .Children(
                    new Label().Text("UserName:").AlignCenterLeft(),
                    new Entry().Placeholder("Kullanıcı Adını Giriniz.").SizeRequest(200,30)
                 ),
                 new HorizontalStackLayout()
                 .Spacing(10)
                 .Children(
                    new Label().Text("Password:").AlignCenterLeft(),
                    new Entry().Placeholder("Parolayı Giriniz.").IsPassword(true).SizeRequest(200, 30)
                 ),
                 new Button()
                 .SizeRequest(100,30)
                 .Text("Login")
            )

         );

    }
   
}
