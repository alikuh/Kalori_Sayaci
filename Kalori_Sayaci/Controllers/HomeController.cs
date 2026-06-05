using Kalori_Sayaci.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims; // Cookie'den kullanýcý Id'sini okumak için gerekli

namespace Kalori_Sayaci.Controllers
{
    [Authorize] // Sadece giriþ yapanlar görebilir
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int kullaniciId = int.Parse(userIdString);

            var kullanici = _context.Kullanicilar.Find(kullaniciId);
            var bugun = DateTime.Today;
            var uygulamaGunu = DateTime.Now.AddHours(-kullanici.GunBaslangicSaati).Date;

            var bugununKayitlari = _context.GunlukKayitlar
                .Include(g => g.Besin)
                .Include(g => g.Tarif)
                    .ThenInclude(t => t.Malzemeler)
                        .ThenInclude(m => m.Besin)
                .Where(g => g.KullaniciId == kullaniciId && g.TuketimTarihi.Date == uygulamaGunu)
                .ToList();

            // 1.  BMR 
            double bmr = (10 * kullanici.Kilo) + (6.25 * kullanici.Boy) - (5 * kullanici.Yas) + (kullanici.Cinsiyet == "Erkek" ? 5 : -161);

            // 2. Hedef Kalori
            double hedefKalori = kullanici.HedefKalori ?? (bmr * 1.375);

            // 3. Makro Hedefleri
            double hedefPro = kullanici.HedefProtein ?? (hedefKalori * 0.30) / 4;
            double hedefKarb = kullanici.HedefKarbonhidrat ?? (hedefKalori * 0.40) / 4;
            double hedefYag = kullanici.HedefYag ?? (hedefKalori * 0.30) / 9;

            // 4. Günlük Tüketim 
            double alinanKalori = 0, alinanProtein = 0, alinanKarb = 0, alinanYag = 0;

            foreach (var kayit in bugununKayitlari)
            {
                // DURUM 1: Kullanýcý TEKÝL BÝR BESÝN yediyse
                if (kayit.Besin != null)
                {
                    double carpan = kayit.Besin.Birim == OlcumBirimi.Adet ? kayit.TuketilenMiktar : (kayit.TuketilenMiktar / 100);
                    alinanKalori += kayit.Besin.Kalori * carpan;
                    alinanProtein += kayit.Besin.Protein * carpan;
                    alinanKarb += kayit.Besin.Karbonhidrat * carpan;
                    alinanYag += kayit.Besin.Yag * carpan;
                }
                // DURUM 2: Kullanýcý KENDÝ TARÝFÝNÝ yediyse 
                else if (kayit.Tarif != null && kayit.Tarif.Malzemeler != null)
                {
                    foreach (var malzeme in kayit.Tarif.Malzemeler)
                    {
                        double carpan = malzeme.Besin.Birim == OlcumBirimi.Adet ? malzeme.Miktar : (malzeme.Miktar / 100);
                        // Eðer tariften 2 porsiyon yenirse, içindeki malzemeleri de 2 ile çarpýyoruz
                        carpan = carpan * kayit.TuketilenMiktar;

                        alinanKalori += malzeme.Besin.Kalori * carpan;
                        alinanProtein += malzeme.Besin.Protein * carpan;
                        alinanKarb += malzeme.Besin.Karbonhidrat * carpan;
                        alinanYag += malzeme.Besin.Yag * carpan;
                    }
                }
            }

            var model = new DashboardViewModel
            {
                HedefKalori = Math.Round(hedefKalori),
                AlinanKalori = Math.Round(alinanKalori),
                HedefProtein = Math.Round(hedefPro),
                AlinanProtein = Math.Round(alinanProtein, 1),
                HedefKarbonhidrat = Math.Round(hedefKarb),
                AlinanKarbonhidrat = Math.Round(alinanKarb, 1),
                HedefYag = Math.Round(hedefYag),
                AlinanYag = Math.Round(alinanYag, 1),
                BugununYemekleri = bugununKayitlari
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult YemekEkle()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int kullaniciId = int.Parse(userIdString);

            ViewBag.Besinler = _context.Besinler
                .Where(b => b.KullaniciId == null || b.KullaniciId == kullaniciId)
                .ToList();

            // KRÝTÝK 1: Tariflerin yanýna kalorisini yazabilmek için içindeki malzemeleri de (Include) çekiyoruz.
            ViewBag.Tarifler = _context.Tarifler
                .Include(t => t.Malzemeler)
                    .ThenInclude(m => m.Besin)
                .Where(t => t.KullaniciId == kullaniciId)
                .ToList();

            return View();
        }
        // 2. YENÝ YEMEÐÝ VERÝTABANINA KAYDET
        [HttpPost]
        public IActionResult YemekEkle(int? besinId, int? tarifId, string ogunTipi, double miktar)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int kullaniciId = int.Parse(userIdString);

            // Kullanýcýnýn "Gün Baþlangýç Saati" (Mantýksal Gün) ayarýný çekiyoruz
            var kullanici = _context.Kullanicilar.Find(kullaniciId);

            // KRÝTÝK 2: Zaman Kaydýrmasý
            DateTime mantiksalGunZamani = DateTime.Now.AddHours(-(kullanici?.GunBaslangicSaati ?? 0));

            var yeniKayit = new GunlukKayit
            {
                KullaniciId = kullaniciId,
                OgunTipi = ogunTipi,
                TuketilenMiktar = miktar,
                TuketimTarihi = mantiksalGunZamani 
            };

            // Ekranda hangisi seçildiyse onu veritabanýna iþle
            if (besinId.HasValue)
            {
                yeniKayit.BesinId = besinId.Value;
            }
            else if (tarifId.HasValue)
            {
                yeniKayit.TarifId = tarifId.Value;
            }

            _context.GunlukKayitlar.Add(yeniKayit);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // 1. BESÝN (HAMMADDE) EKLE SAYFASINI GETÝR
        [HttpGet]
        public IActionResult BesinEkle()
        {
            return View();
        }

        // 2. YENÝ BESÝNÝ VERÝTABANINA KAYDET
        [HttpPost]
        public IActionResult BesinEkle(string ad, string birim, double kalori, double protein, double karbonhidrat, double yag)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int kullaniciId = int.Parse(userIdString);
            var yeniBesin = new Besin
            {
                Ad = ad,
                Birim = birim == "Adet" ? OlcumBirimi.Adet : (birim == "Mililitre" ? OlcumBirimi.Mililitre : OlcumBirimi.Gram),
                Kalori = kalori,
                Protein = protein,
                Karbonhidrat = karbonhidrat,
                Yag = yag,
                KullaniciId = kullaniciId
            }; 

            // Veritabanýna ekle
            _context.Besinler.Add(yeniBesin);
            _context.SaveChanges();

            return RedirectToAction("YemekEkle");
        }

        // 1. TARÝF OLUÞTURMA SAYFASINI GETÝR
        [HttpGet]
        public IActionResult TarifOlustur()
        {

            ViewBag.Besinler = _context.Besinler.ToList();
            return View();
        }

        // 2. TARÝFÝ VE ÝÇÝNDEKÝLERÝ VERÝTABANINA KAYDET
        [HttpPost]
        public IActionResult TarifOlustur(string tarifAdi, List<int> besinIds, List<double> miktarlar, string kayitTuru, string ogunTipi)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int kullaniciId = int.Parse(userIdString);
            var kullanici = _context.Kullanicilar.Find(kullaniciId);

            // Hangi butona basýldý?
            bool tekSeferlik = (kayitTuru == "tekseferlik");

            // Tarifi Oluþtur
            var yeniTarif = new Tarif
            {
                Ad = tarifAdi,
                KullaniciId = kullaniciId,
                TekSeferlikMi = tekSeferlik 
            };
            _context.Tarifler.Add(yeniTarif);
            _context.SaveChanges();

            // Malzemeleri Baðla
            for (int i = 0; i < besinIds.Count; i++)
            {
                var malzeme = new TarifMalzemesi { TarifId = yeniTarif.Id, BesinId = besinIds[i], Miktar = miktarlar[i] };
                _context.TarifMalzemeleri.Add(malzeme);
            }
            _context.SaveChanges();

            // EÐER TEK SEFERLÝKSE: Kütüphaneye gönderme, direkt günlüðe 1 porsiyon olarak yaz!
            if (tekSeferlik)
            {
                DateTime mantiksalGunZamani = DateTime.Now.AddHours(-(kullanici?.GunBaslangicSaati ?? 0));

                var yeniKayit = new GunlukKayit
                {
                    KullaniciId = kullaniciId,
                    OgunTipi = string.IsNullOrEmpty(ogunTipi) ? "Ara Öðün" : ogunTipi,
                    TuketilenMiktar = 1, // Tek seferlik bir tarif olduðu için 1 porsiyon yendi sayýlýr
                    TuketimTarihi = mantiksalGunZamani,
                    TarifId = yeniTarif.Id
                };
                _context.GunlukKayitlar.Add(yeniKayit);
                _context.SaveChanges();

                // Ýþlem bitti, ana sayfadaki makrolara bakmaya gitsin
                return RedirectToAction("Index", "Home");
            }

            // Eðer "Kalýcý Kaydet" dendiyse, standart þekilde Yemek Ekle sayfasýna dönsün
            return RedirectToAction("YemekEkle");
        }


        // ==========================================
        // KÜTÜPHANE YÖNETÝMÝ (LÝSTELEME, SÝLME, DÜZENLEME)
        // ==========================================

        [HttpGet]
        public IActionResult Kutuphane()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int kullaniciId = int.Parse(userIdString);

            // Tüm besinleri ve sadece sana ait olan tarifleri getir
            ViewBag.Besinler = _context.Besinler.ToList();
            ViewBag.Tarifler = _context.Tarifler
                .Include(t => t.Malzemeler)
                .ThenInclude(m => m.Besin)
                .Where(t => t.KullaniciId == kullaniciId && t.TekSeferlikMi == false)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult BesinSil(int id)
        {
            // KRÝTÝK KONTROL: Bu besin daha önce günlüðe veya bir tarife eklendi mi?
            bool kullaniliyorMu = _context.GunlukKayitlar.Any(g => g.BesinId == id) ||
                                  _context.TarifMalzemeleri.Any(t => t.BesinId == id);

            if (kullaniliyorMu)
            {
                TempData["Hata"] = "Bu hammadde geçmiþ günlerde veya bir tarifin içinde kullanýldýðý için SÝLÝNEMEZ! Ancak düzenleyebilirsiniz.";
                return RedirectToAction("Kutuphane");
            }

            var besin = _context.Besinler.Find(id);
            if (besin != null)
            {
                _context.Besinler.Remove(besin);
                _context.SaveChanges();
                TempData["Basari"] = "Besin baþarýyla silindi.";
            }
            return RedirectToAction("Kutuphane");
        }

        [HttpPost]
        public IActionResult TarifSil(int id)
        {
            // Tarif silindiðinde, içindeki malzemeleri de otomatik silmemiz lazým
            var tarif = _context.Tarifler.Include(t => t.Malzemeler).FirstOrDefault(t => t.Id == id);

            bool gunlukteVarMi = _context.GunlukKayitlar.Any(g => g.TarifId == id);
            if (gunlukteVarMi)
            {
                TempData["Hata"] = "Bu tarifi geçmiþ günlerde yediðiniz için SÝLEMEZSÝNÝZ!";
                return RedirectToAction("Kutuphane");
            }

            if (tarif != null)
            {
                _context.Tarifler.Remove(tarif); // Entity Framework malzemeleri de otomatik siler (Cascade Delete)
                _context.SaveChanges();
                TempData["Basari"] = "Tarif baþarýyla silindi.";
            }
            return RedirectToAction("Kutuphane");
        }

        // --- BESÝN (HAMMADDE) DÜZENLEME EKRANI ---
        [HttpGet]
        public IActionResult BesinDuzenle(int id)
        {
            var besin = _context.Besinler.Find(id);
            if (besin == null) return RedirectToAction("Kutuphane");

            return View(besin); // Olan verileri formda göstermek için modele gönderiyoruz
        }

        [HttpPost]
        public IActionResult BesinDuzenle(Besin guncelBesin)
        {
            _context.Besinler.Update(guncelBesin);
            _context.SaveChanges();
            TempData["Basari"] = "Hammadde baþarýyla güncellendi.";
            return RedirectToAction("Kutuphane");
        }
        [HttpGet]
        public IActionResult TarifDuzenle(int id)
        {
            // Tarifi, içindeki malzemelerle birlikte bul
            var tarif = _context.Tarifler
                .Include(t => t.Malzemeler)
                .FirstOrDefault(t => t.Id == id);

            if (tarif == null) return RedirectToAction("Kutuphane");

            // Kullanýcý yeni malzeme eklemek isterse diye tüm besinleri yolluyoruz
            ViewBag.Besinler = _context.Besinler.ToList();
            return View(tarif);
        }

        [HttpPost]
        public IActionResult TarifDuzenle(int id, string tarifAdi, List<int> besinIds, List<double> miktarlar)
        {
            var tarif = _context.Tarifler
                .Include(t => t.Malzemeler)
                .FirstOrDefault(t => t.Id == id);

            if (tarif == null) return RedirectToAction("Kutuphane");

            // 1. Tarifin adýný güncelle
            tarif.Ad = tarifAdi;

            // 2. Çok Kritik: Eski malzemelerin Hepsini veritabanýndan sil (Temiz sayfa açýyoruz)
            _context.TarifMalzemeleri.RemoveRange(tarif.Malzemeler);

            // 3. Ekranda girilen güncel malzemeleri sýfýrdan ekle
            for (int i = 0; i < besinIds.Count; i++)
            {
                var yeniMalzeme = new TarifMalzemesi
                {
                    TarifId = tarif.Id,
                    BesinId = besinIds[i],
                    Miktar = miktarlar[i]
                };
                _context.TarifMalzemeleri.Add(yeniMalzeme);
            }

            _context.SaveChanges();
            TempData["Basari"] = "Tarif baþarýyla güncellendi.";
            return RedirectToAction("Kutuphane");
        }
        [HttpPost]
        public IActionResult KayitSil(int id)
        {
            // Silinecek kaydý bul
            var kayit = _context.GunlukKayitlar.Find(id);

            if (kayit != null)
            {
                _context.GunlukKayitlar.Remove(kayit);
                _context.SaveChanges();
            }

            // Silme iþleminden sonra tekrar ana sayfaya (Dashboard) dön
            return RedirectToAction("Index");
        }
        
        
    } 
} 