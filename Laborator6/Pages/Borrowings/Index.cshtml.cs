using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Borrowings;
public class IndexModel(ApplicationDbContext db) : PageModel
{
    public IList<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    public async Task OnGetAsync() => Borrowings = await db.Borrowings.Include(b => b.Member).Include(b => b.Book).ThenInclude(b => b!.Author).ToListAsync();
}
