using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmanYonetim
{
    public class Aidat
    {
            public  int Id { get; set; }
        public int UyeId { get; set; }
        public string BlokDaireNo { get; set; }
        public int AySira { get; set; }
        public DateTime Tarih { get; set; } 
        public string OdemeTur { get; set; }    
        public decimal Alacak { get; set; }
        public decimal Borc { get; set; }   
        public Boolean Odendimi { get; set; }
        public string Yonetici { get; set; }
        public int FisNo { get; set; }

    }
}
