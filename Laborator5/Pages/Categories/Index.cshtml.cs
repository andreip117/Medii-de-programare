using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Pages.Categories;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<Category> Categories { get; private set; } = new List<Category>();
    public Category? SelectedCategory { get; private set; }
    public IList<Book> Books { get; private set; } = new List<Book>();

    public async Task OnGetAsync(int? id)
    {
        Categories = await context.Categories.AsNoTracking()
            .Include(category => category.BookCategories)
            .OrderBy(category => category.CategoryName)
            .ToListAsync();

        if (id is null) return;
        SelectedCategory = Categories.FirstOrDefault(category => category.ID == id.Value);
        if (SelectedCategory is null) return;

        Books = await context.Books.AsNoTracking()
            .Where(book => book.BookCategories.Any(link => link.CategoryID == id.Value))
            .Include(book => book.Author)
            .OrderBy(book => book.Title)
            .ToListAsync();
    }
}

