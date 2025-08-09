using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace MyMauiApp.Pages;

public partial class Ders11 : FmgLibContentPage
{
    public override void Build()
    {
        this.Content(
            new VerticalStackLayout()
            .Center()
            .Children(
            
            new SearchBar()
            .SizeRequest(300,40)
            .Placeholder("Arama Yap")            
            .CancelButtonColor(Red)
            .SearchCommand(e=>e.Path("SearchCommand"))
            .OnSearchButtonPressed(async (sender, e) =>
            {
                var searchBar=sender as SearchBar;
                var temp =searchBar.Text;


                if(searchBar.IsSoftInputShowing())
                    await searchBar.HideSoftInputAsync(System.Threading.CancellationToken.None);
            })

            )

        );
    }
}
