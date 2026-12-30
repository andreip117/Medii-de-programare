using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Publishers;
public class EditModel(ApplicationDbContext context) : PageModel
{
    [BindProperty] public Publisher Publisher { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound(); var publisher = await context.Publishers.AsNoTracking().FirstOrDefaultAsync(p => p.ID == id);
        if (publisher is null) return NotFound(); Publisher = publisher; return Page();
    }
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null || id != Publisher.ID) return NotFound(); if (!ModelState.IsValid) return Page();
        var existing = await context.Publishers.FindAsync(id.Value); if (existing is null) return NotFound(); existing.PublisherName = Publisher.PublisherName;
        await context.SaveChangesAsync(); return RedirectToPage("Index");
    }
}

