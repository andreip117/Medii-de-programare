using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Publishers;
public class DeleteModel(ApplicationDbContext context) : PageModel
{
    [BindProperty] public Publisher Publisher { get; set; } = null!;
    public int BookCount { get; private set; }
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound(); var publisher = await context.Publishers.AsNoTracking().Include(p => p.Books).FirstOrDefaultAsync(p => p.ID == id);
        if (publisher is null) return NotFound(); Publisher = publisher; BookCount = publisher.Books.Count; return Page();
    }
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null) return NotFound(); var publisher = await context.Publishers.FindAsync(id.Value); if (publisher is null) return NotFound();
        context.Publishers.Remove(publisher); await context.SaveChangesAsync(); return RedirectToPage("Index");
    }
}

