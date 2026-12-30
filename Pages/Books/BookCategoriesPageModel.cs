using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Pages.Books;

public abstract class BookCategoriesPageModel(ApplicationDbContext context) : PageModel
{
    protected ApplicationDbContext Context { get; } = context;
    public IList<AssignedCategoryData> AssignedCategoryDataList { get; private set; } = new List<AssignedCategoryData>();

    protected async Task PopulateAssignedCategoryDataAsync(IEnumerable<int>? selectedCategoryIds = null)
    {
        var selected = (selectedCategoryIds ?? Enumerable.Empty<int>()).ToHashSet();
        var categories = await Context.Categories.AsNoTracking()
            .OrderBy(category => category.CategoryName)
            .ToListAsync();
        AssignedCategoryDataList = categories.Select(category => new AssignedCategoryData
        {
            CategoryID = category.ID,
            CategoryName = category.CategoryName,
            Assigned = selected.Contains(category.ID)
        }).ToList();
    }

    protected async Task UpdateBookCategoriesAsync(Book book, IEnumerable<int>? selectedCategoryIds)
    {
        var selected = (selectedCategoryIds ?? Enumerable.Empty<int>()).Distinct().ToHashSet();
        var currentLinks = await Context.BookCategories
            .Where(link => link.BookID == book.ID)
            .ToListAsync();
        var currentIds = currentLinks.Select(link => link.CategoryID).ToHashSet();

        Context.BookCategories.RemoveRange(currentLinks.Where(link => !selected.Contains(link.CategoryID)));
        foreach (var categoryId in selected.Except(currentIds))
            Context.BookCategories.Add(new BookCategory { BookID = book.ID, CategoryID = categoryId });
        await Context.SaveChangesAsync();
    }

    protected async Task ValidateSelectedCategoriesAsync(IEnumerable<int>? selectedCategoryIds)
    {
        var selected = (selectedCategoryIds ?? Enumerable.Empty<int>()).ToList();
        if (selected.Count != selected.Distinct().Count())
        {
            ModelState.AddModelError(string.Empty, "O categorie a fost selectată de mai multe ori.");
            return;
        }
        if (selected.Count > 0)
        {
            var existingCount = await Context.Categories.CountAsync(category => selected.Contains(category.ID));
            if (existingCount != selected.Count)
                ModelState.AddModelError(string.Empty, "Una sau mai multe categorii selectate nu mai există. Reîncărcați pagina.");
        }
    }
}

