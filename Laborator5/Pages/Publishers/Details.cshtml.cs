using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Publishers;
public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Publisher Publisher { get; private set; } = null!;
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound(); var publisher = await context.Publishers.AsNoTracking().Include(p => p.Books).FirstOrDefaultAsync(p => p.ID == id);
        if (publisher is null) return NotFound(); Publisher = publisher; return Page();
    }
}

