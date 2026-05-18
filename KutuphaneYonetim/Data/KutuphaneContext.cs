using KutuphaneYonetim.Models;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneYonetim.Data
{
    public class KutuphaneContext : DbContext
    {
        public KutuphaneContext(DbContextOptions<KutuphaneContext> options)
            : base(options)
        {
        }
        public DbSet<Kitap> Kitaplar { get; set; } = default!;
    }
}