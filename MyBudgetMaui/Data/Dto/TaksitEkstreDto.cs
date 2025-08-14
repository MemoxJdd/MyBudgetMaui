using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBudgetMaui.Data.Dto
{
    public class TaksitEkstreDto
    {
        public int TaksitId { get; set; }
        public int? TaksitNo { get; set; }
        public string Donem { get; set; }
        public decimal Tutar { get; set; }
        public DateTime HarcamaTarih { get; set; }
        public string Aciklama { get; set; }
        public string Kategori { get; set; }
        public string Kart { get; set; }
        public string PaylasimTipi { get; set; }   // "Kişisel" | "Ortak"
    }
}
