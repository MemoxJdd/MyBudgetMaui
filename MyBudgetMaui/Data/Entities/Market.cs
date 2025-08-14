// MyBudgetMaui/Data/Entities/Market.cs
namespace MyBudgetMaui.Data.Entities;

public class Market
{
    public int Id { get; set; }
    public string Ad { get; set; } = null!;
    public ICollection<Harcama> Harcamalar { get; set; }// = new();
    public ICollection<Taksit> Taksitler { get; set; } //= new(); // (Taksit’te MarketId de tut
}
