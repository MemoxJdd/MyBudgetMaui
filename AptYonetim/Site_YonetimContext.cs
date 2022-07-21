using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AptYonetim;

namespace ApartmanYonetim
{
    public class Site_YonetimContext:DbContext
    {
        public DbSet<Uye> Uyeler { get; set; }
    }
}
