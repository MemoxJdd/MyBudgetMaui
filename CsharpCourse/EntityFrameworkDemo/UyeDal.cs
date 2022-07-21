using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkDemo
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
        //public List<Uye> GetByName(string key)
        //{
        //    using (SiteYonetimContext context = new SiteYonetimContext())
        //    {
        //        return context.Uyeler.Where(p=>p.UyeAdSoyad.Contains(key)).ToList();

        //    }

        //}
        //public List<Uye> GetByUnitPrice(decimal price)
        //{
        //    using (SiteYonetimContext context = new SiteYonetimContext())
        //    {
        //        return context.Uyeler.Where(p => p.UnitPrice>=price).ToList();

        //    }

        //}
        //public List<Uye> GetByUnitPrice(decimal min,decimal max)
        //{
        //    using (SiteYonetimContext context = new SiteYonetimContext())
        //    {
        //        return context.Uyeler.Where(p => p.UnitPrice >= min && p.UnitPrice <= max).ToList();

        //    }

        //}
    //    public Uye GetById(int id)
    //    {
    //        using (SiteYonetimContext context = new SiteYonetimContext())
    //        {
    //            //var result=  context.Products.FirstOrDefault(p=> p.Id==id);
    //            var result = context.Uyeler.SingleOrDefault(p => p.Id == id);
    //            return result;
    //        }
    //    }
    //    public void Add(Uye uye)
    //    {
    //        using (SiteYonetimContext context = new SiteYonetimContext())
    //        {
    //            //context.Products.Add(product);
    //            var entity = context.Entry(uye);
    //            entity.State = EntityState.Added;
    //            context.SaveChanges();
    //        }
           
    //    }
    //    public void Update(Uye uye)
    //    {
    //        using (SiteYonetimContext context = new SiteYonetimContext())
    //        {
    //           var entity=context.Entry(uye);
    //            entity.State = EntityState.Modified;
    //            context.SaveChanges();
    //        }

    //    }
    //    public void Delete(Uye uye)
    //    {
    //        using (SiteYonetimContext context = new SiteYonetimContext())
    //        {
    //            var entity = context.Entry(uye);
    //            entity.State = EntityState.Deleted;
    //            context.SaveChanges();
    //        }

    //    }
    }
}
