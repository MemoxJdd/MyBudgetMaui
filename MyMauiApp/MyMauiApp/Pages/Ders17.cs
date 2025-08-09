using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;

namespace MyMauiApp.Pages;

public partial class Ders17 : FmgLibContentPage
{
    public List<Animal> Animals { get; set; } = new();

    public Ders17()
    {
        BindingContext = this;
        LoadData();
    }
    IndicatorView iv;
    public override void Build()
    {
        this
            .Content(
                new Grid()
                .Children(                    
                       new IndicatorView()
                    .Assign(out iv)
                    .IndicatorSize(10)
                    .IndicatorColor(LightGray)
                    .MaximumVisible(9)
                    .Center()                                     
                    .SelectedIndicatorColor(Blue),

                    new CarouselView()
                       .IndicatorView(iv)
                       .ItemsSource(e => e.Path("Animals"))                    
                       .ItemTemplate(new DataTemplate(()=>
                        new StackLayout() 
                        .Children(
                         new Frame()
                         .HasShadow(true)
                         .BorderColor(DarkGray)
                         .CornerRadius(5)
                         .Margin(20)
                         .SizeRequest(300)
                         
                         .Center()
                            .Content(
                                new StackLayout()
                                .Children(
                                    new Label()
                                    .Text(e=>e.Path("Name"))
                                    .FontAttributes(Bold )
                                    .FontSize(20)
                                    .Center (),
                                        new Image()
                                    .Source(e => e.Path("ImageUrl"))
                                    .SizeRequest(150)
                                    .Aspect(Aspect.AspectFill)
                                    .CenterHorizontal(),
                                        new Label()
                                    .Text(e => e.Path("Lacation"))
                                    .FontAttributes(Bold)
                                    .FontSize(20)
                                    .CenterHorizontal(),

                                             new Label()
                                    .Text(e => e.Path("Details"))
                                    .FontAttributes(Italic)
                                    .CenterHorizontal()
                                    .MaxLines(5)
                                    .LineBreakMode(LineBreakMode.TailTruncation)
                                    )                           
                             
                             
                            )                            
                            
                        )                   
                    
                    ))
                       .OnCurrentItemChanged((sender, e) =>
                         {
                                 Animal PreviousItem = e.PreviousItem as Animal;
                                 Animal CurrentItem = e.CurrentItem as Animal;
                       
                                 //Debug.WriteLine($"")
                         }                    
                    
                       )
                     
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

public class Animal
{
    public string Name { get; set; }
    public string Location { get; set; }
    public string Details { get; set; }
    public string ImageUrl { get; set; }
}
