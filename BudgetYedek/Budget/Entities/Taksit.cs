using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Budget.Entities
{
    using System.ComponentModel.DataAnnotations.Schema;

    public class Taksit
    {
        public int Id { get; set; }

        public int HarcamaId { get; set; }

        [ForeignKey("HarcamaId")]
        public virtual Harcama Harcama { get; set; }

        public int KisiId { get; set; }

        [ForeignKey("KisiId")]
        public virtual Kisi Kisi { get; set; }

        public decimal Tutar { get; set; }

        public int TaksitNo { get; set; }

        public string Ay { get; set; } = string.Empty;

        public DateTime Tarih { get; set; }

        // Bu alan gerekli olmayabilir, Harcama üzerinden zaten TaksitSayısı var.
        [NotMapped]
        public int TaksitSayisi { get; set; }
    }

}
