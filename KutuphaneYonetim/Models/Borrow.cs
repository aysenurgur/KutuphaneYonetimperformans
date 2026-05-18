using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetim.Models
{
    public class Borrow
    {
        public int Id { get; set; }

        // İlişki: Hangi Kitap?
        [Required]
        public int BookId { get; set; }
        public Book? Book { get; set; }

        // Öğrenci Bilgileri
        [Required(ErrorMessage = "Öğrenci adı boş bırakılamaz")]
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Okul numarası boş bırakılamaz")]
        public string StudentNumber { get; set; } = string.Empty; // EKLENDİ

        [Required(ErrorMessage = "Sınıf bilgisi boş bırakılamaz")]
        public string StudentClass { get; set; } = string.Empty; // EKLENDİ

        [Required]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        public DateTime ReturnDate { get; set; }

        public bool IsReturned { get; set; } = false; // Kitap geri geldi mi?
    }
}