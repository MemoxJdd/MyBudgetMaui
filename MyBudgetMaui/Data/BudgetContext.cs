// MyBudgetMaui/Data/BudgetContext.cs
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL; // <-- ekle
using MyBudgetMaui.Data.Entities;

namespace MyBudgetMaui.Data
{
    public class BudgetContext : DbContext
    {
        // Sadece DI ile kullanıyoruz
        public BudgetContext(DbContextOptions<BudgetContext> options) : base(options) { }

        // Design-time için factory var; burada ekstra config yapmaya gerek yok
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Son çare: ortam değişkeni (CI / migration senaryoları için)
                var cs = Environment.GetEnvironmentVariable("SUPABASE_CS");
                if (string.IsNullOrWhiteSpace(cs))
                    throw new InvalidOperationException("Supabase connection string bulunamadı (DI ya da SUPABASE_CS).");

                optionsBuilder.UseNpgsql(cs);
            }
        }

        public DbSet<Kisi> Kisiler => Set<Kisi>();
        public DbSet<Banka> Bankalar => Set<Banka>();
        public DbSet<Kart> Kartlar => Set<Kart>();
        public DbSet<Kategori> Kategoriler => Set<Kategori>();
        public DbSet<Harcama> Harcamalar => Set<Harcama>();
        public DbSet<Taksit> Taksitler => Set<Taksit>();
        public DbSet<Odeme> Odemeler => Set<Odeme>();
        public DbSet<Market> Marketler => Set<Market>();

        
           protected override void OnModelCreating(ModelBuilder mb)
        {
            // ---- Kisiler
            mb.Entity<Kisi>(e =>
            {
                e.ToTable("kisiler");
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.Ad).HasColumnName("ad").HasMaxLength(120).IsRequired();
                e.Property(p => p.Rol).HasColumnName("rol").HasMaxLength(32);
                e.Property(p => p.Aktif).HasColumnName("aktif");
            });

            // ---- Bankalar
            mb.Entity<Banka>(e =>
            {
                e.ToTable("bankalar");
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.Ad).HasColumnName("ad").HasMaxLength(120).IsRequired();
            });

            // ---- Kartlar
            mb.Entity<Kart>(e =>
            {
                e.ToTable("kartlar");
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.KartAdi).HasColumnName("kartadi").HasMaxLength(120).IsRequired();
                e.Property(p => p.BankaId).HasColumnName("bankaid");
                e.Property(p => p.SahipId).HasColumnName("sahipid");

                e.HasOne(k => k.Banka).WithMany(b => b.Kartlar)
                    .HasForeignKey(k => k.BankaId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(k => k.Sahip).WithMany(x => x.Kartlar)
                    .HasForeignKey(k => k.SahipId).OnDelete(DeleteBehavior.Restrict);
            });

            // ---- Kategoriler
            mb.Entity<Kategori>(e =>
            {
                e.ToTable("kategoriler");
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.Ad).HasColumnName("ad").HasMaxLength(80).IsRequired();
            });

            // ---- Marketler
            mb.Entity<Market>(e =>
            {
                e.ToTable("marketler");
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.Ad).HasColumnName("ad").HasMaxLength(120).IsRequired();
            });

            // ---- Harcamalar
            mb.Entity<Harcama>(e =>
            {
                e.ToTable("harcamalar");
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.Tarih).HasColumnName("tarih");
                e.Property(p => p.Tutar).HasColumnName("tutar").HasColumnType("numeric(12,2)");
                e.Property(p => p.Aciklama).HasColumnName("aciklama");
                e.Property(p => p.OrtakMi).HasColumnName("ortakmi");
                e.Property(p => p.KisiId).HasColumnName("kisiid");
                e.Property(p => p.KartId).HasColumnName("kartid");
                e.Property(p => p.KategoriId).HasColumnName("kategoriid");
                e.Property(p => p.MarketId).HasColumnName("marketid");
                e.Property(p => p.TaksitSayisi).HasColumnName("taksitsayisi");

                e.HasOne(h => h.Kisi).WithMany(k => k.Harcamalar)
                    .HasForeignKey(h => h.KisiId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(h => h.Kart).WithMany(k => k.Harcamalar)
                    .HasForeignKey(h => h.KartId).OnDelete(DeleteBehavior.SetNull);
                e.HasOne(h => h.Kategori).WithMany(k => k.Harcamalar)
                    .HasForeignKey(h => h.KategoriId).OnDelete(DeleteBehavior.SetNull);
                e.HasOne(h => h.Market).WithMany(m => m.Harcamalar)
                    .HasForeignKey(h => h.MarketId).OnDelete(DeleteBehavior.SetNull);
            });

            // ---- Taksitler
            mb.Entity<Taksit>(e =>
            {
                e.ToTable("taksitler");
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.HarcamaId).HasColumnName("harcamaid");
                e.Property(p => p.TaksitNo).HasColumnName("taksitno");
                e.Property(p => p.Ay).HasColumnName("ay");
                e.Property(p => p.Tutar).HasColumnName("tutar").HasColumnType("numeric(12,2)");
                e.Property(p => p.OdendiMi).HasColumnName("odendimi");
                e.Property(p => p.Aciklama).HasColumnName("aciklama");
                e.Property(p => p.MarketId).HasColumnName("marketid");

                e.HasIndex(p => new { p.HarcamaId, p.TaksitNo }).IsUnique();

                e.HasOne(t => t.Harcama).WithMany(h => h.Taksitler)
                    .HasForeignKey(t => t.HarcamaId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(t => t.Market).WithMany(m => m.Taksitler)
                    .HasForeignKey(t => t.MarketId).OnDelete(DeleteBehavior.SetNull);
            });

            // ---- Odemeler
            mb.Entity<Odeme>(e =>
            {
                e.ToTable("odemeler");
                e.Property(p => p.Id).HasColumnName("id");
                e.Property(p => p.KisiId).HasColumnName("kisiid");
                e.Property(p => p.Tarih).HasColumnName("tarih");
                e.Property(p => p.Tutar).HasColumnName("tutar").HasColumnType("numeric(12,2)");
                e.Property(p => p.Aciklama).HasColumnName("aciklama");
                e.Property(p => p.Donem).HasColumnName("donem");
                e.Property(p => p.KartId).HasColumnName("kartid");

                e.HasOne(o => o.Kisi).WithMany(k => k.Odemeler)
                    .HasForeignKey(o => o.KisiId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(o => o.Kart).WithMany()
                    .HasForeignKey(o => o.KartId).OnDelete(DeleteBehavior.SetNull);
            });
        }

    }
}

