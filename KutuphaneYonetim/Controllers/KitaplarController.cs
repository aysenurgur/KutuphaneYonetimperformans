using KutuphaneYonetim.Data;
using KutuphaneYonetim.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneYonetim.Controllers
{
    public class KitaplarController : Controller
    {
        private readonly KutuphaneContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;
        private const long MaxFileSize = 2 * 1024 * 1024; // 2MB

        public KitaplarController(KutuphaneContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        public async Task<IActionResult> Index(string sortOrder, string searchString, int? pageNumber, int pageSize = 5)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["DateSortParm"] = sortOrder == "date_asc" ? "date_desc" : "date_asc";
            ViewData["NameSortParm"] = sortOrder == "name_asc" ? "name_desc" : "name_asc";
            ViewData["CurrentFilter"] = searchString;
            ViewData["PageSize"] = pageSize;

            IQueryable<Kitap> kitaplar = _context.Kitaplar;

            if (!String.IsNullOrEmpty(searchString))
                kitaplar = kitaplar.Where(s => s.KitapAd.Contains(searchString) || s.YazarAd.Contains(searchString));

            switch (sortOrder)
            {
                case "name_desc": kitaplar = kitaplar.OrderByDescending(s => s.KitapAd); break;
                case "name_asc": kitaplar = kitaplar.OrderBy(s => s.KitapAd); break;
                case "date_asc": kitaplar = kitaplar.OrderBy(s => s.EklenmeTarihi); break;
                default: kitaplar = kitaplar.OrderByDescending(s => s.EklenmeTarihi); break;
            }

            return View(await PaginatedList<Kitap>.CreateAsync(kitaplar.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var kitap = await _context.Kitaplar.FirstOrDefaultAsync(m => m.Id == id);
            return kitap == null ? NotFound() : View(kitap);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,KitapAd,YazarAd,Tur,SayfaSayisi,BasimYili,Yayinevi")] Kitap kitap, IFormFile? kapakDosyasi)
        {
            if (ModelState.IsValid)
            {
                if (kapakDosyasi != null && kapakDosyasi.Length <= MaxFileSize)
                    kitap.KapakResmi = await SaveImage(kapakDosyasi);
                kitap.EklenmeTarihi = DateTime.Now;
                _context.Add(kitap);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kitap);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var kitap = await _context.Kitaplar.FindAsync(id);
            return kitap == null ? NotFound() : View(kitap);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,KitapAd,YazarAd,Tur,SayfaSayisi,BasimYili,Yayinevi,KapakResmi,EklenmeTarihi")] Kitap kitap, IFormFile? kapakDosyasi, bool resimSil)
        {
            if (id != kitap.Id) return NotFound();
            if (ModelState.IsValid)
            {
                if (resimSil) { DeleteImage(kitap.KapakResmi); kitap.KapakResmi = null; }
                if (kapakDosyasi != null && kapakDosyasi.Length <= MaxFileSize)
                {
                    DeleteImage(kitap.KapakResmi);
                    kitap.KapakResmi = await SaveImage(kapakDosyasi);
                }
                _context.Update(kitap);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kitap);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var kitap = await _context.Kitaplar.FirstOrDefaultAsync(m => m.Id == id);
            return kitap == null ? NotFound() : View(kitap);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kitap = await _context.Kitaplar.FindAsync(id);
            if (kitap != null) { DeleteImage(kitap.KapakResmi); _context.Kitaplar.Remove(kitap); }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string path = Path.Combine(_hostEnvironment.WebRootPath, "images", fileName);
            if (!Directory.Exists(Path.GetDirectoryName(path))) Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using (var stream = new FileStream(path, FileMode.Create)) await file.CopyToAsync(stream);
            return "/images/" + fileName;
        }

        private void DeleteImage(string? path)
        {
            if (string.IsNullOrEmpty(path)) return;
            var fullPath = Path.Combine(_hostEnvironment.WebRootPath, path.TrimStart('/'));
            if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
        }
    }

    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }
        public int TotalPages { get; private set; }
        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            this.AddRange(items);
        }
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}