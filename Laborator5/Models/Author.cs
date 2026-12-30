using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediiProgramareLab2.Models;

public class Author
{
    [Key]
    public int ID { get; set; }

    [Required(ErrorMessage = "Prenumele este obligatoriu.")]
    [StringLength(80)]
    [Display(Name = "Prenume")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Numele este obligatoriu.")]
    [StringLength(80)]
    [Display(Name = "Nume")]
    public string LastName { get; set; } = string.Empty;

    [NotMapped]
    [Display(Name = "Full Name")]
    public string FullName => $"{FirstName} {LastName}".Trim();

    public ICollection<Book> Books { get; set; } = new List<Book>();
}

