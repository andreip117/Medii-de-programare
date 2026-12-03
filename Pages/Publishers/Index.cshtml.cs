using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Publishers;
public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<Publisher> Publishers { get; private set; } = new List<Publisher>();
    public async Task OnGetAsync() => Publishers = await context.Publishers.AsNoTracking().OrderBy(p => p.PublisherName).ToListAsync();
}
