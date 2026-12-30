using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MediiProgramareLab2.Models;
public class Member
{
    public int ID { get; set; }
    [Display(Name = "Prenume")] public string? FirstName { get; set; }
    [Display(Name = "Nume")] public string? LastName { get; set; }
    [Display(Name = "Adresă")] public string? Adress { get; set; }
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Display(Name = "Telefon")] public string? Phone { get; set; }
    [NotMapped, Display(Name = "Nume complet")] public string FullName => $"{FirstName} {LastName}".Trim();
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
