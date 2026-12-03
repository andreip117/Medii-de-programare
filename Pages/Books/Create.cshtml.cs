using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Pages.Books;

public class CreateModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public Book Book { get; set; } = new() { PublishingDate = DateTime.Today };

    public IList<SelectListItem> Authors { get; private set; } = new List<SelectListItem>();
    public IList<SelectListItem> Publishers { get; private set; } = new List<SelectListItem>();

    public async Task OnGetAsync() => await LoadOptionsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        await ValidateRelationsAsync();
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        context.Books.Add(Book);
        await context.SaveChangesAsync();
        return RedirectToPage("Index");
    }

    private async Task ValidateRelationsAsync()
    {
        if (!await context.Authors.AnyAsync(author => author.ID == Book.AuthorID))
            ModelState.AddModelError("Book.AuthorID", "Selectați un autor existent.");
        if (Book.PublisherID.HasValue && !await context.Publishers.AnyAsync(publisher => publisher.ID == Book.PublisherID))
            ModelState.AddModelError("Book.PublisherID", "Selectați o editură existentă sau lăsați câmpul gol.");
    }

    private async Task LoadOptionsAsync()
    {
        Authors = await context.Authors.AsNoTracking()
            .OrderBy(author => author.LastName).ThenBy(author => author.FirstName)
            .Select(author => new SelectListItem($"{author.LastName}, {author.FirstName}", author.ID.ToString()))
            .ToListAsync();
        Publishers = await context.Publishers.AsNoTracking()
            .OrderBy(publisher => publisher.PublisherName)
            .Select(publisher => new SelectListItem(publisher.PublisherName, publisher.ID.ToString()))
            .ToListAsync();
    }
}
