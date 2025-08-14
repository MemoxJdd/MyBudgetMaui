using System.ComponentModel.DataAnnotations.Schema;

namespace MyBudgetMaui.Data.Entities
{
    [Table("Kartlar")]
    public class Kart
    {
        public int Id { get; set; }
        public string KartAdi { get; set; } = string.Empty;


        public int BankaId { get; set; }
        public Banka Banka { get; set; }

        public int SahipId { get; set; }  // Kisi.Id
        public Kisi Sahip { get; set; }

        public int KesimGunu { get; set; }      // Örn: 10
        public int SonOdemeGunu { get; set; }   // Örn: 17 
        public  ICollection<Harcama> Harcamalar { get; set; } = new List<Harcama>();

    }
}