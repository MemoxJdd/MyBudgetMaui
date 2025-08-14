using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBudgetMaui.Data.Dto
{
    public class OdemeDto
    {
        public int Id { get; set; }
        public string KisiAdi { get; set; }
        public string KartAdi { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; }
        public decimal Tutar { get; set; }
        public int? TaksitNo { get; set; }
    }

}
