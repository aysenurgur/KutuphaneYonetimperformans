using Microsoft.AspNetCore.Mvc;

namespace KutuphaneYonetim.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Şimdilik basit tutalım: Kullanıcı adı 'admin', şifre '123' olsun
            if (username == "admin" && password == "123")
            {
                HttpContext.Session.SetString("User", "Admin");
                return RedirectToAction("Index", "Books");
            }
            ViewBag.Hata = "Kullanıcı adı veya şifre yanlış!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}