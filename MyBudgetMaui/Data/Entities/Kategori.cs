using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBudgetMaui.Data.Entities
{
    public class Kategori
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;       
        public string? Aciklama { get; set; }
        public string? Tip { get; set; } // Gelir/Gider

        // Örneğin Harcamalarla ilişkiliyse:
        public ICollection<Harcama> Harcamalar { get; set; } = new List<Harcama>();
    }
}
