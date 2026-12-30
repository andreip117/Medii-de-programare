using Microsoft.AspNetCore.Authorization;
using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Pages.Books;

[Authorize(Roles = "Admin")]
public class CreateModel(ApplicationDbContext context) : BookCategoriesPageModel(context)
{
    [BindProperty] public Book Book { get; set; } = new() { PublishingDate = DateTime.Today };
    [BindProperty] public List<int> SelectedCategoryIds { get; set; } = new();
    public IList<SelectListItem> Authors { get; private set; } = new List<SelectListItem>();
    public IList<SelectListItem> Publishers { get; private set; } = new List<SelectListItem>();

    public async Task OnGetAsync()
    {
        await LoadOptionsAsync();
        await PopulateAssignedCategoryDataAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await ValidateRelationsAsync();
        await ValidateSelectedCategoriesAsync(SelectedCategoryIds);
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            await PopulateAssignedCategoryDataAsync(SelectedCategoryIds);
            return Page();
        }

        Context.Books.Add(Book);
        await Context.SaveChangesAsync();
        await UpdateBookCategoriesAsync(Book, SelectedCategoryIds);
        return RedirectToPage("Index");
    }

    private async Task ValidateRelationsAsync()
    {
        if (!await Context.Authors.AnyAsync(author => author.ID == Book.AuthorID))
            ModelState.AddModelError("Book.AuthorID", "Selectați un autor existent.");
        if (Book.PublisherID.HasValue && !await Context.Publishers.AnyAsync(publisher => publisher.ID == Book.PublisherID))
            ModelState.AddModelError("Book.PublisherID", "Selectați o editură existentă sau lăsați câmpul gol.");
    }

    private async Task LoadOptionsAsync()
    {
        Authors = await Context.Authors.AsNoTracking()
            .OrderBy(author => author.LastName).ThenBy(author => author.FirstName)
            .Select(author => new SelectListItem($"{author.LastName}, {author.FirstName}", author.ID.ToString()))
            .ToListAsync();
        Publishers = await Context.Publishers.AsNoTracking()
            .OrderBy(publisher => publisher.PublisherName)
            .Select(publisher => new SelectListItem(publisher.PublisherName, publisher.ID.ToString()))
            .ToListAsync();
    }
}

