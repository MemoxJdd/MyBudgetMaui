using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiteYonetim
{
    public class Site_YonetimContext:DbContext
    {
        public DbSet<Uye> Uyeler { get; set; }
    }
}
