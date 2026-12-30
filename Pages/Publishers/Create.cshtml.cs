using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace MediiProgramareLab2.Pages.Publishers;
public class CreateModel(ApplicationDbContext context) : PageModel
{
    [BindProperty] public Publisher Publisher { get; set; } = new();
    public void OnGet() { }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page(); context.Publishers.Add(Publisher); await context.SaveChangesAsync(); return RedirectToPage("Index");
    }
}

