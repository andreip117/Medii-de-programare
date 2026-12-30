using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Authors;
public class DeleteModel(ApplicationDbContext context) : PageModel
{
    [BindProperty] public Author Author { get; set; } = null!;
    public int BookCount { get; private set; }
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound(); var author = await context.Authors.AsNoTracking().Include(a => a.Books).FirstOrDefaultAsync(a => a.ID == id);
        if (author is null) return NotFound(); Author = author; BookCount = author.Books.Count; return Page();
    }
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null) return NotFound(); var author = await context.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.ID == id);
        if (author is null) return NotFound();
        if (author.Books.Count > 0) { Author = author; BookCount = author.Books.Count; ModelState.AddModelError(string.Empty, "Autorul nu poate fi șters cât timp are cărți asociate. Ștergeți sau reasignați cărțile mai întâi."); return Page(); }
        context.Authors.Remove(author); await context.SaveChangesAsync(); return RedirectToPage("Index");
    }
}

