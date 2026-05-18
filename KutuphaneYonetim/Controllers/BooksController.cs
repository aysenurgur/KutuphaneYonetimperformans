using Microsoft.AspNetCore.Mvc;
using KutuphaneYonetim.Models;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneYonetim.Controllers
{
    public class BooksController : Controller
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        // Kitapları Listeleme + Arama
        public async Task<IActionResult> Index(string searchString)
        {
            // Oturum kontrolü
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("User")))
            {
                return RedirectToAction("Login", "Account");
            }

            var kitaplar = from k in _context.Books
                           select k;

            // Arama işlemi
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                kitaplar = kitaplar.Where(k =>
                    k.Title.Contains(searchString) ||
                    k.Author.Contains(searchString));
            }

            return View(await kitaplar.ToListAsync());
        }

        // Kitap Ekleme Sayfası
        public IActionResult Create()
        {
            return View();
        }

        // Kitap Ekleme İşlemi (POST)
        [HttpPost]
        public async Task<IActionResult> Create(Book book)
        {
            // Eğer hata varsa
            if (!ModelState.IsValid)
            {
                return View(book);
            }

            try
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Veri tabanına kaydedilirken hata oluştu: " + ex.Message);
                return View(book);
            }
        }

        // Kitap Silme
        public async Task<IActionResult> Delete(int id)
        {
            var kitap = await _context.Books.FindAsync(id);

            if (kitap != null)
            {
                _context.Books.Remove(kitap);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Düzenleme Sayfası
        public async Task<IActionResult> Edit(int id)
        {
            var kitap = await _context.Books.FindAsync(id);

            if (kitap == null)
                return NotFound();

            return View(kitap);
        }

        // Düzenleme İşlemi
        [HttpPost]
        public async Task<IActionResult> Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Update(book);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(book);
        }
    }
}