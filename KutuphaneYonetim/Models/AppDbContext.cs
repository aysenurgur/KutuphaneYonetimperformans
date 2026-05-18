using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace KutuphaneYonetim.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }

        // Yeni eklediğimiz ödünç alma tablosu
        public DbSet<Borrow> Borrows { get; set; }
    }
}