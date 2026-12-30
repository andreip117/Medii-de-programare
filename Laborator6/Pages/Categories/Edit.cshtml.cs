using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Categories;
public class EditModel(ApplicationDbContext context) : PageModel
{
    [BindProperty] public Category Category { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound(); var category = await context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.ID == id);
        if (category is null) return NotFound(); Category = category; return Page();
    }
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null || id != Category.ID) return NotFound(); if (!ModelState.IsValid) return Page();
        var existing = await context.Categories.FindAsync(id.Value); if (existing is null) return NotFound();
        existing.CategoryName = Category.CategoryName; await context.SaveChangesAsync(); return RedirectToPage("Index");
    }
}

