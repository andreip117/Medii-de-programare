using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Categories;
public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<Category> Categories { get; private set; } = new List<Category>();
    public async Task OnGetAsync() => Categories = await context.Categories.AsNoTracking()
        .Include(category => category.BookCategories)
        .OrderBy(category => category.CategoryName).ToListAsync();
}
