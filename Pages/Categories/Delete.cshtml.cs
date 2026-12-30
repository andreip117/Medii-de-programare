using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Categories;
public class DeleteModel(ApplicationDbContext context) : PageModel
{
    [BindProperty] public Category Category { get; set; } = null!;
    public int BookCount { get; private set; }
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound(); var category = await context.Categories.AsNoTracking().Include(c => c.BookCategories).FirstOrDefaultAsync(c => c.ID == id);
        if (category is null) return NotFound(); Category = category; BookCount = category.BookCategories.Count; return Page();
    }
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null) return NotFound(); var category = await context.Categories.Include(c => c.BookCategories).FirstOrDefaultAsync(c => c.ID == id);
        if (category is null) return NotFound();
        context.Categories.Remove(category); await context.SaveChangesAsync(); return RedirectToPage("Index");
    }
}

