using Microsoft.EntityFrameworkCore;

namespace Kalori_Sayaci.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Besin> Besinler { get; set; }
        public DbSet<Tarif> Tarifler { get; set; }
        public DbSet<TarifMalzemesi> TarifMalzemeleri { get; set; }
        public DbSet<GunlukKayit> GunlukKayitlar { get; set; }
    }
}
