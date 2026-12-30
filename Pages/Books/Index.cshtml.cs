using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Pages.Books;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<Book> Books { get; private set; } = new List<Book>();
    public string CurrentSort { get; private set; } = string.Empty;
    public string TitleSort { get; private set; } = string.Empty;
    public string AuthorSort { get; private set; } = string.Empty;
    public string SearchString { get; private set; } = string.Empty;

    public async Task OnGetAsync(string? sortOrder, string? searchString)
    {
        CurrentSort = sortOrder ?? string.Empty;
        SearchString = searchString?.Trim() ?? string.Empty;
        TitleSort = CurrentSort == "title_asc" ? "title_desc" : "title_asc";
        AuthorSort = CurrentSort == "author_asc" ? "author_desc" : "author_asc";

        IQueryable<Book> books = context.Books.AsNoTracking()
            .Include(book => book.Author)
            .Include(book => book.Publisher)
            .Include(book => book.BookCategories).ThenInclude(link => link.Category);

        if (!string.IsNullOrWhiteSpace(SearchString))
        {
            books = books.Where(book => book.Title.Contains(SearchString)
                || book.Author.FirstName.Contains(SearchString)
                || book.Author.LastName.Contains(SearchString));
        }

        books = CurrentSort switch
        {
            "title_desc" => books.OrderByDescending(book => book.Title),
            "author_asc" => books.OrderBy(book => book.Author.LastName).ThenBy(book => book.Author.FirstName).ThenBy(book => book.Title),
            "author_desc" => books.OrderByDescending(book => book.Author.LastName).ThenByDescending(book => book.Author.FirstName).ThenBy(book => book.Title),
            _ => books.OrderBy(book => book.Title)
        };

        Books = await books.ToListAsync();
    }
}

