using Kalori_Sayaci.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Kalori_Sayaci.Controllers
{
    [Authorize] // Sadece giriş yapanlar profiline bakabilir
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Profil Sayfasını Görüntüle
        [HttpGet]
        public IActionResult Index()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var kullanici = _context.Kullanicilar.Find(int.Parse(userIdString));

            if (kullanici == null) return RedirectToAction("Login", "Account");

            return View(kullanici);
        }

        // 2. Profil ve Hedefleri Güncelle
        [HttpPost]
        public IActionResult Update(Kullanici guncelKullanici)
        {
            var dbKullanici = _context.Kullanicilar.Find(guncelKullanici.Id);
            if (dbKullanici != null)
            {
                dbKullanici.HedefKalori = guncelKullanici.HedefKalori;
                dbKullanici.HedefProtein = guncelKullanici.HedefProtein;
                dbKullanici.HedefKarbonhidrat = guncelKullanici.HedefKarbonhidrat;
                dbKullanici.HedefYag = guncelKullanici.HedefYag;
                dbKullanici.Kilo = guncelKullanici.Kilo;
                dbKullanici.Boy = guncelKullanici.Boy;
                dbKullanici.GunBaslangicSaati = guncelKullanici.GunBaslangicSaati;

                _context.SaveChanges();
                TempData["Basari"] = "Hedefleriniz başarıyla güncellendi!";
            }
            return RedirectToAction("Index", "Home");
        }
    }
}