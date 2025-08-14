// File: Budget.Entities/BudgetContext.cs
using System;
using System.IO;

using Microsoft.EntityFrameworkCore;

namespace Budget.Entities
{
    public class BudgetContext : DbContext


    {
        public static class BudgetDb
        {
            // Uygulama açılırken buraya tam yol vererek override edeceğiz.
            public static string? CustomConnectionString { get; set; }
        }


        public DbSet<Kisi> Kisiler { get; set; } = null!;
        public DbSet<Banka> Bankalar { get; set; } = null!;
        public DbSet<Kart> Kartlar { get; set; } = null!;
        public DbSet<Harcama> Harcamalar { get; set; } = null!;
        public DbSet<Taksit> Taksitler { get; set; } = null!;
        public DbSet<Odeme> Odemeler { get; set; } = null!;
        public DbSet<Kategori> Kategoriler { get; set; } = null!;

        public BudgetContext() { }
        public BudgetContext(DbContextOptions<BudgetContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            if (!optionsBuilder.IsConfigured)
            {
                string conn;
                if (!string.IsNullOrWhiteSpace(BudgetDb.CustomConnectionString))
                {
                    conn = BudgetDb.CustomConnectionString!;
                }
                else
                {
                    // Varsayılan (eski) yol – istersen tut
                    var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    var path = Path.Combine(folder, "budget.db");
                    conn = $"Data Source={path}";
                }

                optionsBuilder.UseSqlite(conn);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kisi>(e =>
            {
                e.ToTable("Kisiler");
                e.HasKey(x => x.Id);
                e.Property(x => x.Ad).HasMaxLength(100);
                e.Property(x => x.AdSoyad).HasMaxLength(150);
                e.Property(x => x.Rol).HasMaxLength(50);
            });

            modelBuilder.Entity<Banka>(e =>
            {
                e.ToTable("Bankalar");
                e.HasKey(x => x.Id);
                e.Property(x => x.Ad).HasMaxLength(120).IsRequired();
            });

            modelBuilder.Entity<Kart>(e =>
            {
                e.ToTable("Kartlar");
                e.HasKey(x => x.Id);
                e.Property(x => x.KartAdi).HasMaxLength(120).IsRequired();
                e.Property(x => x.KesimGunu);
                e.Property(x => x.SonOdemeGunu);

                e.HasOne(x => x.Banka)
                 .WithMany()
                 .HasForeignKey(x => x.BankaId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Sahip)
                 .WithMany()
                 .HasForeignKey(x => x.SahipId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Kategori>(e =>
            {
                e.ToTable("Kategoriler");
                e.HasKey(x => x.Id);
                e.Property(x => x.Ad).HasMaxLength(120).IsRequired();
                e.Property(x => x.Aciklama).HasMaxLength(300);
                e.Property(x => x.Tip).HasMaxLength(50); // Gelir/Gider
            });

            modelBuilder.Entity<Harcama>(e =>
            {
                e.ToTable("Harcamalar");
                e.HasKey(x => x.Id);
                e.Property(x => x.Aciklama).HasMaxLength(300);
                e.Property(x => x.Tutar).HasPrecision(18, 2);

                e.HasOne(x => x.Kisi)
                 .WithMany()
                 .HasForeignKey(x => x.KisiId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Kart)
                 .WithMany()
                 .HasForeignKey(x => x.KartId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Kategori)
                 .WithMany()
                 .HasForeignKey(x => x.KategoriId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Taksit>(e =>
            {
                e.ToTable("Taksitler");
                e.HasKey(x => x.Id);
                e.Property(x => x.Tutar).HasPrecision(18, 2);
                e.Property(x => x.Ay).HasMaxLength(7); // YYYY-MM

                e.HasOne(x => x.Harcama)
                 .WithMany()
                 .HasForeignKey(x => x.HarcamaId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Odeme>(e =>
            {
                e.ToTable("Odemeler");
                e.HasKey(x => x.Id);
                e.Property(x => x.Aciklama).HasMaxLength(300);
                e.Property(x => x.Tutar).HasPrecision(18, 2);

                e.HasOne(x => x.Kisi)
                 .WithMany()
                 .HasForeignKey(x => x.KisiId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Kart)
                 .WithMany()
                 .HasForeignKey(x => x.KartId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}

    // ==== Entities ====

  /*  public class Kisi
    {
        public int Id { get; set; }
        public string? Ad { get; set; }
        public string? AdSoyad { get; set; }
        public string? Rol { get; set; }
    }

    public class Banka
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
    }

    public class Kart
    {
        public int Id { get; set; }
        public string KartAdi { get; set; } = "";
        public int BankaId { get; set; }
        public int SahipId { get; set; }
        public int KesimGunu { get; set; }
        public int SonOdemeGunu { get; set; }

        public Banka? Banka { get; set; }
        public Kisi? Sahip { get; set; }
    }

    public class Kategori
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public string? Aciklama { get; set; }
        public string? Tip { get; set; } // Gelir/Gider
    }

    public class Harcama
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public int KisiId { get; set; }
        public int? KartId { get; set; }
        public int? KategoriId { get; set; }
        public decimal Tutar { get; set; }
        public string? Aciklama { get; set; }
        public bool OrtakMi { get; set; }
        public int? TaksitSayisi { get; set; }

        public Kisi? Kisi { get; set; }
        public Kart? Kart { get; set; }
        public Kategori? Kategori { get; set; }
    }

    public class Taksit
    {
        public int Id { get; set; }
        public int HarcamaId { get; set; }
        public decimal Tutar { get; set; }
        public int TaksitNo { get; set; }
        public string Ay { get; set; } = "";
        public bool OdendiMi { get; set; }
        public DateTime? OdemeTarihi { get; set; }

        public Harcama? Harcama { get; set; }
    }

    public class Odeme
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public int KisiId { get; set; }
        public int? KartId { get; set; }
        public decimal Tutar { get; set; }
        public string? Aciklama { get; set; }

        public Kisi? Kisi { get; set; }
        public Kart? Kart { get; set; }
    }
}*/