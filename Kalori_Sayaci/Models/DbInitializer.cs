using System.Linq;

namespace Kalori_Sayaci.Models
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            // Eğer veritabanında zaten bir kullanıcı varsa, tohumlama daha önce yapılmış demektir, işlemi durdur.
            if (context.Kullanicilar.Any())
            {
                return;
            }

            // 1. Kendi test hesabını (Admin) oluştur
            var admin = new Kullanici
            {
                Ad = "Patron", // Kendi ismini yazabilirsin
                Email = "admin@kalori.com",
                Sifre = "12345", // Test aşamasında olduğumuz için şifreleme (hash) yapmadan düz yazıyoruz
                Yas = 25,
                Boy = 180,
                Kilo = 80,
                Cinsiyet = "Erkek"
            };
            context.Kullanicilar.Add(admin);

            

            // 2. Sisteme test için 3 adet temel besin ekle
            var besinler = new Besin[]
            {
                new Besin { Ad = "Yumurta", Birim = OlcumBirimi.Adet, Kalori = 75, Protein = 6.0, Karbonhidrat = 0.5, Yag = 5.0 },
                new Besin { Ad = "Yulaf", Birim = OlcumBirimi.Gram, Kalori = 389, Protein = 16.9, Karbonhidrat = 66.3, Yag = 6.9 },
                new Besin { Ad = "Tavuk Göğsü", Birim = OlcumBirimi.Gram, Kalori = 165, Protein = 31.0, Karbonhidrat = 0.0, Yag = 3.6 }
            };
            context.Besinler.AddRange(besinler);

            // 3. Eklenen bu verileri MSSQL'e kaydet
            context.SaveChanges();
        }
    }
}