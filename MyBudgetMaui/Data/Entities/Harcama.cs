// MyBudgetMaui/Data/Entities/Harcama.cs
namespace MyBudgetMaui.Data.Entities;

public class Harcama
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public decimal Tutar { get; set; }
    public string? Aciklama { get; set; }
    public bool OrtakMi { get; set; }

    public int KisiId { get; set; }
    public Kisi Kisi { get; set; } = null!;

    public int? KartId { get; set; }
    public Kart? Kart { get; set; }

    public int? KategoriId { get; set; }
    public Kategori? Kategori { get; set; }

    public int? TaksitSayisi { get; set; }
    public ICollection<Taksit> Taksitler { get; set; } = new List<Taksit>();

    // YENİ: Market
    public int? MarketId { get; set; }
    public Market? Market { get; set; }
}
