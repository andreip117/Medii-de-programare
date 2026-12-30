using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Borrowings;
public class DeleteModel(ApplicationDbContext db) : PageModel
{
    public Borrowing Borrowing { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int id) { var b = await db.Borrowings.Include(x => x.Member).Include(x => x.Book).ThenInclude(x => x!.Author).FirstOrDefaultAsync(x => x.ID == id); if (b == null) return NotFound(); Borrowing = b; return Page(); }
    public async Task<IActionResult> OnPostAsync(int id) { var b = await db.Borrowings.FindAsync(id); if (b == null) return NotFound(); db.Borrowings.Remove(b); await db.SaveChangesAsync(); return RedirectToPage("Index"); }
}
