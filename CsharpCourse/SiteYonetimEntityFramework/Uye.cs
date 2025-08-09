using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiteYonetimEntityFramework
{
    public class Uye
    {
        public int DaireId { get; set; }
        public int KategoriId { get; set; }
        public string UyeAdSoyad { get; set; }
        public int AidatTurId { get; set; }
        public string Telefon { get; set; }
        public DateTime IlkTarih { get; set; }
        public DateTime SonTarih { get; set; }
    }
}
