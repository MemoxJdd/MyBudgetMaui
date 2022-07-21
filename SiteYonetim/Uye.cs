using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiteYonetim
{
    public class Uye
    {
        public int Id { get; set; }
        public int KategoriId { get; set; }
        public int DaireId { get; set; }
        public string UyeAdSoyad { get; set; }        
        
        public int AidatTurId { get; set; }
        public int Telefon { get; set; }
       // public DateTime IlkTarih { get; set; } 
       // public DateTime SonTarih { get; set; }  
    }
}
