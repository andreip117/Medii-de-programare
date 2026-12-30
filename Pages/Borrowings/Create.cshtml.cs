using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Pages.Borrowings;
public class CreateModel(ApplicationDbContext db) : PageModel
{
    [BindProperty] public Borrowing Borrowing { get; set; } = new();
    public SelectList Books { get; set; } = null!;
    public SelectList Members { get; set; } = null!;
    private async Task LoadAsync() {
        var books = await db.Books.Include(b => b.Author).ToListAsync();
        Books = new SelectList(books.Select(b => new { b.ID, Name = b.Title + " - " + b.Author.FullName }), "ID", "Name");
        Members = new SelectList(await db.Members.ToListAsync(), "ID", "FullName");
    }
    public async Task OnGetAsync() => await LoadAsync();
    public async Task<IActionResult> OnPostAsync() {
        if (!await db.Books.AnyAsync(b => b.ID == Borrowing.BookID) || !await db.Members.AnyAsync(m => m.ID == Borrowing.MemberID)) ModelState.AddModelError("", "Selectați cartea și membrul.");
        if (!ModelState.IsValid) { await LoadAsync(); return Page(); }
        db.Borrowings.Add(Borrowing); await db.SaveChangesAsync(); return RedirectToPage("Index");
    }
}
