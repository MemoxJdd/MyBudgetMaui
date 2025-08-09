using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiteYonetimEntityFramework
{
    public class UyeDal
    {
       public List<Uye> GetAll()
        {
            using (SiteYonetimContext context = new SiteYonetimContext())
            {
                return context.Uyeler.ToList();

            }
        }
        public void Add(Uye uye) 
        {
            using (SiteYonetimContext context = new SiteYonetimContext())
            {
               context.Uyeler.Add(uye);
                context.SaveChanges();

            }
        }              
      
    }
}
