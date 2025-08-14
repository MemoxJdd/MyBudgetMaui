using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBudgetMaui.Data.Dto
{
   
    
        public class TaksitOdemeDurumuDto
        {
           // public int TaksitId { get; set; }
            public int TaksitNo { get; set; }
            public string KisiAdi { get; set; }
            public string KartAdi { get; set; }
            public DateTime Tarih { get; set; }
            public string Ay { get; set; }
            public decimal Tutar { get; set; }
            public string Aciklama { get; set; }
            public bool OdendiMi { get; set; }

           
        }
    


}
