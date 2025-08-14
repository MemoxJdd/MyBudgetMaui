using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBudgetMaui.Data.Dto
{
    public class KisiDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;  // CS8601 uyarısını kesmek için varsayılan
        public string Rol { get; set; } = string.Empty; // CS8601 uyarısını kesmek için varsayılan
        public bool Aktif { get; set; } = true;   // <-- EKLE
    }
}
