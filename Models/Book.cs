using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediiProgramareLab2.Models;

public class Book
{
    [Key]
    public int ID { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Titlul trebuie să aibă între 3 și 150 de caractere.")]
    [Display(Name = "Book Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selectați un autor.")]
    [Display(Name = "Autor")]
    public int AuthorID { get; set; }

    public Author Author { get; set; } = null!;

    [Display(Name = "Editură")]
    public int? PublisherID { get; set; }

    public Publisher? Publisher { get; set; }

    [Required(ErrorMessage = "Prețul este obligatoriu.")]
    [Range(typeof(decimal), "0.01", "500", ErrorMessage = "Prețul trebuie să fie între 0,01 și 500.")]
    [Column(TypeName = "decimal(6, 2)")]
    [Display(Name = "Preț")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Data publicării este obligatorie.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data publicării")]
    public DateTime PublishingDate { get; set; }

    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();

    public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
}

