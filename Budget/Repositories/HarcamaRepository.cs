using Budget.Entities;

using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Budget.Repositories
{
    public class HarcamaRepository
    {
        private readonly BudgetContext _context;

        public HarcamaRepository()
        {
            _context = new BudgetContext();
        }

        public List<string> GetDistinctAciklamalar()
        {
            return _context.Harcamalar
                .Where(h => !string.IsNullOrEmpty(h.Aciklama))
                .Select(h => h.Aciklama.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }

        public void KaydetVeyaGuncelleVeTaksitEkle(Harcama harcama)
        {
            using (var db = new BudgetContext())
            {
                Harcama mevcutHarcama = null;

                if (harcama.Id > 0)
                {
                    mevcutHarcama = db.Harcamalar
                                      .Include(h => h.Taksitler)
                                      .FirstOrDefault(h => h.Id == harcama.Id);

                    if (mevcutHarcama != null)
                    {
                        db.Taksitler.RemoveRange(mevcutHarcama.Taksitler);
                        db.Entry(mevcutHarcama).CurrentValues.SetValues(harcama);
                    }
                }

                if (mevcutHarcama == null)
                {
                    mevcutHarcama = harcama;
                    db.Harcamalar.Add(mevcutHarcama);
                }

                db.SaveChanges();

                // TAKSİT OLUŞTURMA
                var kart = db.Kartlar.FirstOrDefault(k => k.Id == mevcutHarcama.KartId);
                int kesimGunu = kart?.KesimGunu ?? 12;

                DateTime ilkTaksitTarihi = mevcutHarcama.Tarih.Day <= kesimGunu
                    ? new DateTime(mevcutHarcama.Tarih.Year, mevcutHarcama.Tarih.Month, 1)
                    : new DateTime(mevcutHarcama.Tarih.Year, mevcutHarcama.Tarih.Month, 1).AddMonths(1);

                int taksitSayisi = mevcutHarcama.TaksitSayisi;
                decimal toplamTutar = mevcutHarcama.Tutar;
                decimal taksitTutari = Math.Round(toplamTutar / taksitSayisi, 2);

                if (mevcutHarcama.OrtakMi)
                {
                    var ortaklar = db.Kisiler.Where(k => k.Rol == "ortak").ToList();
                    int ortakSayisi = ortaklar.Count;
                    decimal kisiBasiTaksit = Math.Round(taksitTutari / ortakSayisi, 2);

                    for (int i = 0; i < taksitSayisi; i++)
                    {
                        foreach (var kisi in ortaklar)
                        {
                            db.Taksitler.Add(new Taksit
                            {
                                HarcamaId = mevcutHarcama.Id,
                                KisiId = kisi.Id,
                                Tarih = mevcutHarcama.Tarih,
                                Ay = ilkTaksitTarihi.AddMonths(i).ToString("yyyy-MM"),
                                TaksitNo = i + 1,
                                Tutar = kisiBasiTaksit
                            });
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < taksitSayisi; i++)
                    {
                        db.Taksitler.Add(new Taksit
                        {
                            HarcamaId = mevcutHarcama.Id,
                            KisiId = mevcutHarcama.KisiId,
                            Tarih = mevcutHarcama.Tarih,
                            Ay = ilkTaksitTarihi.AddMonths(i).ToString("yyyy-MM"),
                            TaksitNo = i + 1,
                            Tutar = taksitTutari
                        });
                    }
                }

                db.SaveChanges();
            }
        }
    }
}
