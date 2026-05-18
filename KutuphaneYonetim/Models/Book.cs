using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.Models
{
    public class Book
    {
        public int Id { get; set; }

        // Bunların yanına da ? koyalım ki sistem "boş mu geldi" diye şüphelenip kaydı durdurmasın
        public string? Title { get; set; }

        public string? Author { get; set; }

        public string? Category { get; set; }

        public int? Stock { get; set; }
    }
}