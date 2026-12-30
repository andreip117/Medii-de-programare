using System.ComponentModel.DataAnnotations;
namespace MediiProgramareLab2.Models;
public class Borrowing
{
    public int ID { get; set; }
    [Display(Name = "Membru")] public int MemberID { get; set; }
    public Member? Member { get; set; }
    [Display(Name = "Carte")] public int BookID { get; set; }
    public Book? Book { get; set; }
    [DataType(DataType.Date), Display(Name = "Data returnării")] public DateTime ReturnDate { get; set; }
}
