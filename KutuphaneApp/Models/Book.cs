using System.ComponentModel.DataAnnotations;

namespace KutuphaneApp.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kitap adı boş bırakılamaz.")]
        [MaxLength(100, ErrorMessage = "Kitap adı en fazla 100 karakter olabilir.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yazar adı boş bırakılamaz.")]
        [MaxLength(50, ErrorMessage = "Yazar adı en fazla 50 karakter olabilir.")]
        public string Author { get; set; } = string.Empty;

        [Range(0.01, 10000, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
        public decimal Price { get; set; }

        [Range(0, 10000, ErrorMessage = "Stok 0 veya daha büyük olmalıdır.")]
        public int Stock { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}