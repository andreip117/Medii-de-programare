using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MediiProgramareLab2.Models;
public class Member
{
    public int ID { get; set; }
    [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage = "Prenumele trebuie să înceapă cu majusculă.")]
    [StringLength(30, MinimumLength = 3)]
    [Display(Name = "Prenume")] public string? FirstName { get; set; }
    [RegularExpression(@"^[A-Z]+[a-z\s]*$", ErrorMessage = "Numele trebuie să înceapă cu majusculă.")]
    [StringLength(30, MinimumLength = 3)]
    [Display(Name = "Nume")] public string? LastName { get; set; }
    [StringLength(70)]
    [Display(Name = "Adresă")] public string? Adress { get; set; }
    [Required, EmailAddress] public string Email { get; set; } = "";
    [RegularExpression(@"^0[0-9]{3}[-. ]?[0-9]{3}[-. ]?[0-9]{3}$", ErrorMessage = "Telefonul trebuie să înceapă cu 0 și să aibă 10 cifre.")]
    [Display(Name = "Telefon")] public string? Phone { get; set; }
    [NotMapped, Display(Name = "Nume complet")] public string FullName => $"{FirstName} {LastName}".Trim();
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
