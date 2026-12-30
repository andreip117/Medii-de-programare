using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Authors;
public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<Author> Authors { get; private set; } = new List<Author>();
    public async Task OnGetAsync() => Authors = await context.Authors.AsNoTracking().OrderBy(a => a.LastName).ThenBy(a => a.FirstName).ToListAsync();
}

