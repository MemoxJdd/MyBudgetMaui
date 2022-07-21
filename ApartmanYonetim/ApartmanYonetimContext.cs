using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmanYonetim
{
    public class ApartmanYonetimContext:DbContext
    {
        public DbSet<Aidat>  Aidatlar { get; set; }      
        
    }

    
}
