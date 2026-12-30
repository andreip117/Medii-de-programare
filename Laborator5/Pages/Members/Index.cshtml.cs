using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Members;
public class IndexModel(ApplicationDbContext db) : PageModel
{
    public IList<Member> Members { get; set; } = new List<Member>();
    public async Task OnGetAsync() => Members = await db.Members.ToListAsync();
}
