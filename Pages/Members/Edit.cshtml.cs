using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace MediiProgramareLab2.Pages.Members;
public class EditModel(ApplicationDbContext db) : PageModel
{
    [BindProperty] public Member Member { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int id) { var member = await db.Members.FindAsync(id); if (member == null) return NotFound(); Member = member; return Page(); }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid) return Page();
        var member = await db.Members.FindAsync(id); if (member == null) return NotFound();
        member.FirstName = Member.FirstName; member.LastName = Member.LastName; member.Adress = Member.Adress; member.Phone = Member.Phone;
        await db.SaveChangesAsync(); return RedirectToPage("Index");
    }
}
