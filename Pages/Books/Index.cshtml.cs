using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Pages.Books;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<Book> Books { get; private set; } = new List<Book>();

    public async Task OnGetAsync()
    {
        Books = await context.Books
            .AsNoTracking()
            .Include(book => book.Author)
            .Include(book => book.Publisher)
            .Include(book => book.BookCategories).ThenInclude(link => link.Category)
            .OrderBy(book => book.Title)
            .ToListAsync();
    }
}
