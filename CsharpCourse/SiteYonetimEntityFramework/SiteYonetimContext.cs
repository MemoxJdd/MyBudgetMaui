using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
namespace SiteYonetimEntityFramework
{
    public class SiteYonetimContext:DbContext
    {
        public DbSet<Uye> Uyeler { get; set; }
    }
}
