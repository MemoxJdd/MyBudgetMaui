using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Budget.Entities
{
    public class Kategori
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;

        // Örneğin Harcamalarla ilişkiliyse:
        public ICollection<Harcama> Harcamalar { get; set; } = new List<Harcama>();
    }
}
