using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.Models
{
    public class Kitap
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kitap adı zorunludur.")]
        [Display(Name = "Kitap Adı")]
        public string KitapAd { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yazar adı zorunludur.")]
        [Display(Name = "Yazar Adı")]
        public string YazarAd { get; set; } = string.Empty;

        [Display(Name = "Kitap Türü")]
        public string? Tur { get; set; }

        [Display(Name = "Sayfa Sayısı")]
        public int? SayfaSayisi { get; set; }

        [Display(Name = "Basım Yılı")]
        public int? BasimYili { get; set; }

        [Display(Name = "Yayınevi")]
        public string? Yayinevi { get; set; }

        [Display(Name = "Kapak Resmi")]
        public string? KapakResmi { get; set; }

        public DateTime EklenmeTarihi { get; set; } = DateTime.Now;
    }
}