using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBudgetMaui.Data.Entities
{
    
    
        public class Banka
        {
            public int Id { get; set; }
            public string Ad { get; set; } = string.Empty;

            // Navigation
            public ICollection<Kart> Kartlar { get; set; }
        
        }
    

}
