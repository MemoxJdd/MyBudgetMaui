using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Budget.Entities
{
    
    
        public class Banka
        {
            public int Id { get; set; }
            public string BankaAdi { get; set; } = string.Empty;

            // Navigation
            public ICollection<Kart> Kartlar { get; set; }
        
        }
    

}
