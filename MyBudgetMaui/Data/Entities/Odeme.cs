// MyBudgetMaui/Data/Entities/Odeme.cs
namespace MyBudgetMaui.Data.Entities;

public class Odeme
{
    public int Id { get; set; }
    public int KisiId { get; set; }
    public Kisi Kisi { get; set; } = null!;
    public DateTime Tarih { get; set; }
    public decimal Tutar { get; set; }
    public string? Aciklama { get; set; }

    // Yeni: Ödeme hangi döneme ait?
    public string? Donem { get; set; } // örnek: "2025-08"

    // Yeni: Ödeme hangi kartla yapıldı?
    public int? KartId { get; set; }
    public Kart? Kart { get; set; }
}
