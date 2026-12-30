using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace MediiProgramareLab2.Pages.Members;
public class DetailsModel(ApplicationDbContext db) : PageModel
{
    public Member Member { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int id) { var member = await db.Members.FindAsync(id); if (member == null) return NotFound(); Member = member; return Page(); }
}
