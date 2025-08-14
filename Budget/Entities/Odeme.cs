using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Budget.Entities
{
    public class Odeme
    {
        public int Id { get; set; }
        public int KisiId { get; set; }
        public DateTime Tarih { get; set; }
        public int? KartId { get; set; }
        public string Aciklama { get; set; } = string.Empty;
        public decimal Tutar { get; set; }
        public string Donem { get; set; } = string.Empty;

        // Navigation property
        public Kisi Kisi { get; set; }
        public Kart? Kart { get; set; }
    }

}
