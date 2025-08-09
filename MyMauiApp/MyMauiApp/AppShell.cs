namespace MyMauiApp
{
    public partial class AppShell : Shell
    {
      
        public AppShell()
        {
            
            this
           .ShellNavBarIsVisible(false) 
           .FlyoutHeaderBehavior(FlyoutHeaderBehavior.CollapseOnScroll)
           .Items(
                new FlyoutItem()
                .FlyoutDisplayOptions(FlyoutDisplayOptions.AsMultipleItems)
               .Items(
                   new Tab()
                   .Title("Domestic")
                   .Icon("dotnet_bot.png")
                   .Items(
                       new ShellContent()
                       .Title("Ders4")
                       .Icon("dotnet_bot.png")
                       .ContentTemplate(()=>new Ders4()),
                       new ShellContent()
                       .Title("Ders5")
                       .Icon("dotnet_bot.png")
                       .ContentTemplate(()=>new Ders5())
                       
                   ),
                    new ShellContent()
                       .Title("Ders6")
                       .Icon("dotnet_bot.png")
                       .ContentTemplate(() => new Ders6()),
                       new ShellContent()
                       .Title("Ders7")
                       .Icon("dotnet_bot.png")
                       .ContentTemplate(() => new Ders7()),
                       new ShellContent()
                       .Title("Ders8")
                       .Icon("dotnet_bot.png")
                       .ContentTemplate(() => new Ders8())
               ),
         
                 new ShellContent()
                        .Title("Ders9")
                        .Icon("dotnet_bot.png")
                        .ContentTemplate(() => new Ders9())

            
              /*          
             new TabBar()
            .Items(
              new Tab().Title("Ders4").Items(new ShellContent().ContentTemplate(() => new Ders4())),
              new Tab().Title("Ders5").Items(new ShellContent().ContentTemplate(() => new Ders5())),
              new Tab().Title("Ders6").Items(new ShellContent().ContentTemplate(() => new Ders6())),
              new Tab()
              .Title("Ders7")
              .Icon("dotnet_bot.png")
              .Items(new ShellContent()
              .ContentTemplate(() => new Ders7()))

            )
              */

           );
            


        }

       
    }
}
