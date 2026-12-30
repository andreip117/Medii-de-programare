using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Pages.Books;

public class DetailsModel(ApplicationDbContext context) : PageModel
{
    public Book Book { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound();
        var book = await context.Books.AsNoTracking()
            .Include(item => item.Author).Include(item => item.Publisher)
            .Include(item => item.BookCategories).ThenInclude(link => link.Category)
            .FirstOrDefaultAsync(item => item.ID == id);
        if (book is null) return NotFound();
        Book = book;
        return Page();
    }
}

