using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiteYonetimCalisma2907
{
    public class SiteYonetimContext : DbContext
    {
        public DbSet<uye> Uyeler{get;set;}

    }
}
