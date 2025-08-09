using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace MyMauiApp.Pages;

public partial class Ders15 : FmgLibContentPage
{
    public Ders15()
    {
        BindingContext = this; 
    }
    public List<Monkey> Monkeys { get; set; }
    public override void Build()
    {
        LoadData();

        this
        .Content(
             new ListView()
                 .Margin(10)
                 .ItemsSource(e=>e.Path("Monkeys"))
                 .IsPullToRefreshEnabled(true)
                  .ItemTemplate(new DataTemplate(()=>
                    new ViewCell().View(
                        new Grid()
                        .RowDefinitions(e=>e.Auto().Auto())
                        .ColumnDefinitions(e=>e.Auto().Auto())
                        .Padding(10)
                        .Children(
                            new Image()
                           .Source(e=>e.Path("ImageUrl"))
                            .SizeRequest(250)
                            .Aspect(Aspect.AspectFill)
                            .RowSpan(2),
                             new Label()
                            .Text(e => e.Path("Name"))
                            .FontAttributes(Bold)
                            .Column(1),

                            new Label()
                            .Text(e => e.Path("Details"))
                            .FontAttributes(Bold)
                            .Column(1)
                            .Row(1),

                             new Label()
                            .Text(e => e.Path("Location"))
                            .FontAttributes(Bold)
                            .Row(2)
                            .Column(1) 
                            .AlignBottom()
                             
                            
                        )
                        
                    ))
                  )
        );
    }

    private void LoadData() {
        Monkeys= new List<Monkey>();

       Monkeys.Add(new Monkey
        {
            Name = "Baboon",
            Location="Afrika & Asya",
            Details="Baboon",
            ImageUrl="baboon.png"

        });

        Monkeys.Add(new Monkey
        {
            Name = "Capuchin Monkey",
            Location = "Central & South America",
            Details = "Capuchin Monkey",
            ImageUrl = "capuchin.png"

        });
        Monkeys.Add(new Monkey
        {
            Name = "Blue Monkey",
            Location = "Central & East Africa",
            Details = "Blue Monkey",
            ImageUrl = "bluemonkey.png"

        });
        Monkeys.Add(new Monkey
        {
            Name = "Scuirrel Monkey",
            Location = "Central & South America",
            Details = "Scuirrel Monkey",
            ImageUrl = "scuirrel.png"

        });
        Monkeys.Add(new Monkey
        {
            Name = "Golden Lion Tamarin",
            Location = "Brazil",
            Details = "Golden Lion Tamarin",
            ImageUrl = "goldenlion.png"

        });

    }
}
public class Monkey
{
    public string Name { get; set; }
    public string Location { get; set; }
    public string Details { get; set; }
    public string ImageUrl { get; set; }
}
