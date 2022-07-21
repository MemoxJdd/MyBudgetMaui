using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmanYonetim
{
    public class AidatDal
    {
        public List<Aidat> GetAll()
        {
            using (ApartmanYonetimContext context = new ApartmanYonetimContext())
            {

                return context.Aidatlar.ToList();
            }

        }
            


    }
}
