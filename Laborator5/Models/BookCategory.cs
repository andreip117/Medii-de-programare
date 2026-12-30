using System.ComponentModel.DataAnnotations;
namespace MediiProgramareLab2.Models;
public class BookCategory
{
    [Key] public int ID { get; set; }
    [Required] public int BookID { get; set; }
    public Book Book { get; set; } = null!;
    [Required] public int CategoryID { get; set; }
    public Category Category { get; set; } = null!;
}

