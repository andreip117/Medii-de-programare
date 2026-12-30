using System.ComponentModel.DataAnnotations;

namespace MediiProgramareLab2.Models;

public class Publisher
{
    [Key]
    public int ID { get; set; }

    [Required(ErrorMessage = "Numele editurii este obligatoriu.")]
    [StringLength(120)]
    [Display(Name = "Nume editură")]
    public string PublisherName { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}

