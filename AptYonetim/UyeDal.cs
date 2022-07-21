using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ApartmanYonetim;

namespace AptYonetim
{
    public class UyeDal
    {
                public List<Uye> GetAll()
        {
            using (Site_YonetimContext context = new Site_YonetimContext())
            {
                return context.Uyeler.ToList();

            }

          
        }

        public void Add(Uye uye)
        {
            using (Site_YonetimContext context = new Site_YonetimContext())
            {
                context.Uyeler.Add(uye);
                context.SaveChanges();

            }
        }
    }
}
