using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Authors;
public class EditModel(ApplicationDbContext context) : PageModel
{
    [BindProperty] public Author Author { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound(); var author = await context.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.ID == id);
        if (author is null) return NotFound(); Author = author; return Page();
    }
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null || id != Author.ID) return NotFound(); if (!ModelState.IsValid) return Page();
        var existing = await context.Authors.FindAsync(id.Value); if (existing is null) return NotFound();
        existing.FirstName = Author.FirstName; existing.LastName = Author.LastName;
        await context.SaveChangesAsync(); return RedirectToPage("Index");
    }
}

