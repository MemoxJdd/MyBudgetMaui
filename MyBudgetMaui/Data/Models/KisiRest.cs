using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace MyBudgetMaui.Data.Models;

[Table("kisiler")]
public class KisiRest : BaseModel
{
    [PrimaryKey("id", false)] public int Id { get; set; }

    [Column("ad")] public string Ad { get; set; } = string.Empty;
    [Column("rol")] public string? Rol { get; set; }
    [Column("aktif")] public bool Aktif { get; set; } = true;
}
