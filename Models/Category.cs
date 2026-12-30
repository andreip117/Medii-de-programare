using System.ComponentModel.DataAnnotations;
namespace MediiProgramareLab2.Models;
public class Category
{
    [Key] public int ID { get; set; }
    [Required(ErrorMessage = "Numele categoriei este obligatoriu.")]
    [StringLength(100)]
    [Display(Name = "Nume categorie")]
    public string CategoryName { get; set; } = string.Empty;
    public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
}

