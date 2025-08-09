using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

namespace MyMauiApp.Pages;

public partial class Ders18 : FmgLibContentPage
{
    public List<Animal> Animals { get; set; } = new();

    public Ders18()
    {
        BindingContext = this;
        LoadData();
    }
   
    public override void Build()
    {
        this
            .Content(               

                    new CollectionView()                       
                       .ItemsSource(e => e.Path("Animals"))
                       .Margin(10)
                       .ItemsLayout(
                            new LinearItemsLayout(ItemsLayoutOrientation.Vertical)
                            .ItemSpacing(10)
                       )
                        .ItemTemplate(new DataTemplate(()=>
                        new SwipeView()
                            .RightItems(
                            new SwipeItem()
                            .Text("Delete")
                            .BackgroundColor(Red)
                            .OnClicked((sender, e) =>
                            {
                                var temp = (sender as SwipeItem).Text;

                            })
                            )
                              .LeftItems(
                            new SwipeItem()
                            .Text("Favorite")
                            .BackgroundColor(Green)
                            .OnClicked((sender,e) =>
                            {
                                var temp = (sender as SwipeItem).Text;

                            })

                            )
                           .Content(
                            new Grid()
                             .RowDefinitions(e=>e.Auto().Auto())
                             .ColumnDefinitions(e=>e.Auto().Auto())
                             .Spacing(5)
                             .Padding(5)
                               .Children(
                                       new Image()
                                    .Source(e => e.Path("ImageUrl"))
                                    .SizeRequest(150)
                                    .Aspect(Aspect.AspectFill)
                                    .CenterHorizontal(),
                                        new Label()
                                    .Text(e => e.Path("Name"))
                                    .FontAttributes(Bold)
                                    .FontSize(20)
                                    .CenterHorizontal(),

                                        new Label()
                                    .Text(e => e.Path("Location"))
                                    .FontAttributes(Italic)
                                    .CenterHorizontal()
                                    .MaxLines(5)

                           )    ))
                        )
            );
    }

    private void LoadData()
    {
        for (int i = 1; i <= 9; i++)
        {
            Animals.Add(new Animal
            {
                ImageUrl = "baboon.png",
                Name = $"Monkey {i}",
                Details = $"Details{i}",
                Location = $"Location {i}"
            });
        }
    }
}
