using Kalori_Sayaci.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Kalori_Sayaci.Controllers
{
    public class AccountController : Controller
    {
        // Veritabanı köprümüzü çağırıyoruz
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Giriş Sayfasını Getir (Sadece Tasarımı Gösterir)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 2. Butona Basıldığında Çalışacak Metot
        [HttpPost]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            // Veritabanında bu email ve şifreye sahip biri var mı?
            var kullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == email && x.Sifre == sifre);

            if (kullanici != null)
            {
                // Kullanıcı bulundu! Şimdi ona bir kimlik kartı (Claim) hazırlıyoruz
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, kullanici.Ad),
                    new Claim(ClaimTypes.Email, kullanici.Email),
                    new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()) // Hangi kullanıcı olduğunu Id'den anlayacağız
                };

                // Kimlik kartını onaylıyoruz
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // Tarayıcıya çerezi (Cookie) yazdırıyoruz ki sistemde giriş yapmış sayılsın
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                // Başarılı girişten sonra uygulamanın ana sayfasına yönlendir
                return RedirectToAction("Index", "Home");
            }

            // Eğer kullanıcı bulunamadıysa:
            TempData["Hata"] = "E-posta veya şifre hatalı!";
            return View();
        }

        // Çıkış Yapma Metodu (İleride kullanacağız)
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}