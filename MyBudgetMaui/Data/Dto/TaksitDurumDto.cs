using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBudgetMaui.Data.Dto
{
    public class TaksitDurumDto
    {
        public string Kisi { get; set; }
        public string Kart { get; set; }
        public string Harcama { get; set; }
        public string Ay { get; set; }
       // public int TaksitId { get; set; }
        public int TaksitNo { get; set; }
        public decimal Tutar { get; set; }
        public bool OdendiMi { get; set; }
        

    }


}
