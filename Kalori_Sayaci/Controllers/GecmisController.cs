using Kalori_Sayaci.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Kalori_Sayaci.Controllers
{
    [Authorize]
    public class GecmisController : Controller
    {
        private readonly AppDbContext _context;

        public GecmisController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // 1. ÖNCE KİMLİK TESPİTİ
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Login", "Account");
            int kullaniciId = int.Parse(userIdString);

            // 2. KULLANICI AYARLARINI ÇEK
            var kullanici = _context.Kullanicilar.Find(kullaniciId);
            int kaydirmaSaati = kullanici?.GunBaslangicSaati ?? 0;

            // 3. MANTIKSAL GÜNÜ HESAPLA
            // Örneğin saat 01:30 ve ayar 03:00 ise, burası bize "Dün"ün tarihini verir.
            var uygulamaGunu = DateTime.Now.AddHours(-kaydirmaSaati).Date;

            // 4. VERİLERİ FİLTRELE VE GRUPLA
            var gecmisVeriler = _context.GunlukKayitlar
                .Include(g => g.Besin)
                .Include(g => g.Tarif).ThenInclude(t => t.Malzemeler).ThenInclude(m => m.Besin)
                // KRİTİK DÜZELTME: DateTime.Today YERİNE uygulamaGunu KULLANIYORUZ!
                .Where(g => g.KullaniciId == kullaniciId && g.TuketimTarihi.Date < uygulamaGunu)
                .AsEnumerable()
                .GroupBy(g => g.TuketimTarihi.Date)
                .OrderByDescending(g => g.Key)
                .Select(g => new GecmisOzetViewModel
                {
                    Tarih = g.Key,
                    ToplamKalori = Math.Round(g.Sum(x => {
                        if (x.Besin != null)
                        {
                            double carpan = x.Besin.Birim == OlcumBirimi.Adet ? x.TuketilenMiktar : (x.TuketilenMiktar / 100);
                            return x.Besin.Kalori * carpan;
                        }
                        return x.Tarif?.Malzemeler.Sum(m => (m.Besin.Birim == OlcumBirimi.Adet ? m.Miktar : m.Miktar / 100) * x.TuketilenMiktar * m.Besin.Kalori) ?? 0;
                    })),
                    KayitSayisi = g.Count()
                }).ToList();

            return View(gecmisVeriler);
        }

        // Belirli bir günün detaylarını görmek istersen:
        public IActionResult Detay(DateTime tarih)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int kullaniciId = int.Parse(userIdString);

            var oGununKayitlari = _context.GunlukKayitlar
                .Include(g => g.Besin)
                .Include(g => g.Tarif).ThenInclude(t => t.Malzemeler).ThenInclude(m => m.Besin)
                .Where(g => g.KullaniciId == kullaniciId && g.TuketimTarihi.Date == tarih.Date)
                .OrderBy(g => g.OgunTipi)
                .ToList();

            // 1. O Günün TOPLAM Makrolarını Hesapla
            double toplamKca = 0, toplamPro = 0, toplamKarb = 0, toplamYag = 0;

            foreach (var kayit in oGununKayitlari)
            {
                if (kayit.Besin != null)
                {
                    var c = kayit.Besin.Birim == OlcumBirimi.Adet ? kayit.TuketilenMiktar : kayit.TuketilenMiktar / 100;
                    toplamKca += kayit.Besin.Kalori * c;
                    toplamPro += kayit.Besin.Protein * c;
                    toplamKarb += kayit.Besin.Karbonhidrat * c;
                    toplamYag += kayit.Besin.Yag * c;
                }
                else if (kayit.Tarif != null)
                {
                    foreach (var m in kayit.Tarif.Malzemeler)
                    {
                        var c = (m.Besin.Birim == OlcumBirimi.Adet ? m.Miktar : m.Miktar / 100) * kayit.TuketilenMiktar;
                        toplamKca += m.Besin.Kalori * c;
                        toplamPro += m.Besin.Protein * c;
                        toplamKarb += m.Besin.Karbonhidrat * c;
                        toplamYag += m.Besin.Yag * c;
                    }
                }
            }

            // 2. Hesaplanan toplamları View'a gönder
            ViewBag.SecilenTarih = tarih.ToString("dd MMMM yyyy");
            ViewBag.ToplamKca = Math.Round(toplamKca);
            ViewBag.ToplamPro = Math.Round(toplamPro, 1);
            ViewBag.ToplamKarb = Math.Round(toplamKarb, 1);
            ViewBag.ToplamYag = Math.Round(toplamYag, 1);

            return View(oGununKayitlari);
        }

    }

    // Küçük bir yardımcı model (Aynı dosya içinde veya Models altında oluşturulabilir)
    public class GecmisOzetViewModel
    {
        public DateTime Tarih { get; set; }
        public double ToplamKalori { get; set; }
        public int KayitSayisi { get; set; }
    }

}