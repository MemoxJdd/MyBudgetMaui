using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;


using Microsoft.EntityFrameworkCore;

namespace Budget.Entities
{
    public class BudgetContext : DbContext

    {
        public BudgetContext()
        {
        }

        public BudgetContext(DbContextOptions<BudgetContext> options) : base(options)
        {
        }

        public DbSet<Kisi> Kisiler { get; set; }
        public DbSet<Odeme> Odemeler { get; set; }
        public DbSet<Harcama> Harcamalar { get; set; }
        public DbSet<Taksit> Taksitler { get; set; }        
        public DbSet<Banka> Bankalar { get; set; }
        public DbSet<Kart> Kartlar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }




        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=HP\\SQLEXPRESS;Database=Budget;User Id=mm;Password=Mm123456!;TrustServerCertificate=True;");
                // veya senin gerçek bağlantı cümlen
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Banka-Kart ilişkisi
            modelBuilder.Entity<Kart>()
                .HasOne(k => k.Banka)
                .WithMany(b => b.Kartlar)
                .HasForeignKey(k => k.BankaId)
                .OnDelete(DeleteBehavior.Restrict); // Cascade yok!

            // Kart-Kisi ilişkisi (Kart sahibi)
            modelBuilder.Entity<Kart>()
                .HasOne(k => k.Sahip)
                .WithMany() // Sahip'in Kartlar koleksiyonu yoksa
                .HasForeignKey(k => k.SahipId)
                .OnDelete(DeleteBehavior.Restrict);

            // Harcama-Kisi ilişkisi
            modelBuilder.Entity<Harcama>()
                .HasOne(h => h.Kisi)
                .WithMany(k => k.Harcamalar)
                .HasForeignKey(h => h.KisiId)
                .OnDelete(DeleteBehavior.Restrict);

            // Harcama-Kart ilişkisi
            modelBuilder.Entity<Harcama>()
                .HasOne(h => h.Kart)
                .WithMany() // Kart'ın Harcamalar koleksiyonu yoksa
                .HasForeignKey(h => h.KartId)
                .OnDelete(DeleteBehavior.SetNull); // Kart silinirse harcama silinmez, null olur

            // Harcama-Kategori ilişkisi
            modelBuilder.Entity<Harcama>()
                .HasOne(h => h.Kategori)
                .WithMany(k => k.Harcamalar)
                .HasForeignKey(h => h.KategoriId)
                .OnDelete(DeleteBehavior.SetNull); // Kategori silinirse harcama silinmez, null olur

            // Taksit-Harcama ilişkisi
            modelBuilder.Entity<Taksit>()
                .HasOne(t => t.Harcama)
                .WithMany(h => h.Taksitler)
                .HasForeignKey(t => t.HarcamaId)
                .OnDelete(DeleteBehavior.Cascade); // Harcama silinirse taksitler silinsin

            // Taksit-Kisi ilişkisi
            modelBuilder.Entity<Taksit>()
                .HasOne(t => t.Kisi)
                .WithMany(k => k.Taksitler)
                .HasForeignKey(t => t.KisiId)
                .OnDelete(DeleteBehavior.Restrict);

            // Odeme-Kisi ilişkisi
            modelBuilder.Entity<Odeme>()
                .HasOne(o => o.Kisi)
                .WithMany(k => k.Odemeler)
                .HasForeignKey(o => o.KisiId)
                .OnDelete(DeleteBehavior.Restrict);

            // Diğer ayarlar...
        }


    }
}
