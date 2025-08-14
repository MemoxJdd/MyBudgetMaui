
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBudgetMaui.Data.Entities
{

    public class Kisi
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public bool Aktif { get; set; }
        public string Rol { get; set; } = string.Empty; // örneğin: "ortak", "bireysel"
                                                        // public bool Aktif { get; set; } = true;

        // Navigation property
        public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
        public ICollection<Harcama> Harcamalar { get; set; } = new List<Harcama>();
        public ICollection<Taksit> Taksitler { get; set; } = new List<Taksit>();
        public ICollection<Kart> Kartlar { get; set; } = new List<Kart>();

    }


}
