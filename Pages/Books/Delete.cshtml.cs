using Microsoft.AspNetCore.Authorization;
using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Pages.Books;

[Authorize(Roles = "Admin")]
public class DeleteModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public Book Book { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return NotFound();
        var book = await context.Books.AsNoTracking()
            .Include(item => item.Author).Include(item => item.Publisher)
            .FirstOrDefaultAsync(item => item.ID == id);
        if (book is null) return NotFound();
        Book = book;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null) return NotFound();
        var book = await context.Books.FindAsync(id.Value);
        if (book is null) return NotFound();
        context.Books.Remove(book);
        await context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}

