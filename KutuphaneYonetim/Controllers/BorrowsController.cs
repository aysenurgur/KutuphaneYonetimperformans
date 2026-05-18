using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KutuphaneYonetim.Models;

namespace KutuphaneYonetim.Controllers
{
    public class BorrowsController : Controller
    {
        private readonly AppDbContext _context;

        public BorrowsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Ödünç Verilen Kitapları Listeleme (Index)
        public async Task<IActionResult> Index()
        {
            // Kitap bilgilerini de (Include) çekerek listeyi getiriyoruz
            var borrows = await _context.Borrows.Include(b => b.Book).ToListAsync();
            return View(borrows);
        }

        // 2. Ödünç Verme Sayfasını Açma (Get)
        public IActionResult Create(int bookId)
        {
            var book = _context.Books.Find(bookId);
            if (book == null) return NotFound();

            // Kitap adını ve ID'sini View tarafına gönderiyoruz
            ViewBag.BookTitle = book.Title;
            ViewBag.BookId = bookId;

            return View();
        }

        // 3. Ödünç Verme İşlemini Kaydetme (Post)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,StudentName,StudentNumber,StudentClass,BorrowDate,ReturnDate")] Borrow borrow)
        {
            if (ModelState.IsValid)
            {
                _context.Add(borrow);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(borrow);
        }

        // 4. Ödünç Kaydını Silme (Post) - YENİ EKLENDİ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var borrow = await _context.Borrows.FindAsync(id);
            if (borrow != null)
            {
                _context.Borrows.Remove(borrow);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}