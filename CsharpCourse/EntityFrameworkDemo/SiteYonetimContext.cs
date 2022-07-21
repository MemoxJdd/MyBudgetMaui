using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkDemo
{
    public class SiteYonetimContext : DbContext
    {
        public DbSet<Uye> Uyeler { get; set; }


    }
}
