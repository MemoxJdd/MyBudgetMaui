using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Budget.Entities
{
    public class Harcama
    {
        public int Id { get; set; }
        public int KisiId { get; set; }       
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; } = string.Empty;
        public decimal Tutar { get; set; }
        public bool OrtakMi { get; set; }
        public int TaksitSayisi { get; set; }
        public int? KategoriId { get; set; }
        public virtual Kategori Kategori { get; set; }

        // Navigation properties
        public virtual Kisi Kisi { get; set; }
        public int? KartId { get; set; }
        [ForeignKey("KartId")]
        public  virtual Kart? Kart { get; set; }
        public ICollection<Taksit> Taksitler { get; set; }
    }
}
