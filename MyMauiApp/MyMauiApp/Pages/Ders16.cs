using System.Runtime.InteropServices.Marshalling;





namespace MyMauiApp.Pages;

public partial class Ders16 : FmgLibContentPage
{
    public List<Animals> Animals { get; set; } = new();

    public Ders16()
    {
        BindingContext = this;
        LoadData();
    }
  
    public override void Build()
    {


        this
        .Content(
                 new RefreshView()
                 .OnRefreshing(async (sender, e) =>
                     {
                      // Animals = new();

                      await Task.Delay(5000);

                          LoadData();
                     ((RefreshView)sender).IsRefreshing=false;
                     }               
              

                 )


            .Content(
                     new CollectionView()
                     .Margin(10)
                     .Header(
                         
                         new Grid()
                         .Children(
                             new Label()
                            .Text("Hayvanlar")
                             .FontAttributes(Italic)
                            .FontSize(20)
                            .TextColor(Red)
                             .Center()                  

                         )              
                                          
                         
                         
                     )
                      .Footer(

                         new Grid()
                         .Children(
                             new Label()
                            .Text("dotNet MauiFmgLibContentPage ")
                             .FontAttributes(Italic)
                            .FontSize(20)
                            .TextColor(Red)
                             .Center()

                         )



                      )

                      .SelectionMode(SelectionMode.None)
                      .ItemsSource(e => e.Path(nameof(Animals)))
                      .ItemsLayout(
                             new GridItemsLayout(ItemsLayoutOrientation.Vertical)
                              .Span(2)
                              .HorizontalItemSpacing(30)
                              .VerticalItemSpacing(10)

                             // new LinearItemsLayout(ItemsLayoutOrientation.Vertical)
                             //.ItemSpacing(10)                           

                      )

                 .ItemTemplate(new DataTemplate(() =>
                    new Grid()
                    .RowDefinitions(e => e.Auto().Auto())
                    .ColumnDefinitions(e => e.Auto().Auto())
                    .Spacing(15)
                    .Padding(10)
                    .Children(
                       new Image()
                       .Source(e => e.Path("ImageUrl"))
                       .SizeRequest(60)
                       .Aspect(Aspect.AspectFill)
                       .RowSpan(2),

                       new Label()
                       .Text(e => e.Path("Name"))
                       .FontAttributes(Bold)
                       .Column(1),
                        new Label()
                       .Text(e => e.Path("Location"))
                       .FontAttributes(Bold)
                       .Column(1)
                       .Row(1)

                    )
                 ))
                     .EmptyView(               
                          new Grid()
                         .Children(
                            new Label()
                             .Text("Listemiz Boş")
                             .FontAttributes(Bold)
                             .FontSize(20)
                             .TextColor(Red)
                             .Center()
                         )               
          
                         
                         
            )        )
                                     



        );
    }
    private void LoadData()
    {
        for (int i = 1; i <= 25; i++)        
        {
            Animals.Add(new()
            {
                ImageUrl = "baboon.png",
                Name = $"Monkey {i}",
                Details = $"Details{i}",
                Location = $"Location {i}"

            });
        }
    }

   
}
public class Animals
{
    public string Name { get; set; }
    public string Location { get; set; }
    public string Details { get; set; }
    public string ImageUrl { get; set; }
}
