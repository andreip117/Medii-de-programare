using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Categories;
public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Category Category { get; private set; } = null!;
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound();
        var category = await context.Categories.AsNoTracking().Include(c => c.BookCategories)
            .FirstOrDefaultAsync(c => c.ID == id);
        if (category is null) return NotFound(); Category = category; return Page();
    }
}

