using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Authors;
public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Author Author { get; private set; } = null!;
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound(); var author = await context.Authors.AsNoTracking().Include(a => a.Books).FirstOrDefaultAsync(a => a.ID == id);
        if (author is null) return NotFound(); Author = author; return Page();
    }
}

