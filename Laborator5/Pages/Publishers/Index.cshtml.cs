using MediiProgramareLab2.Data;
using MediiProgramareLab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Pages.Publishers;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    public PublisherIndexData PublisherIndexData { get; private set; } = new();
    public Publisher? SelectedPublisher { get; private set; }

    public async Task OnGetAsync(int? id)
    {
        PublisherIndexData.Publishers = await context.Publishers.AsNoTracking()
            .Include(publisher => publisher.Books)
                .ThenInclude(book => book.Author)
            .OrderBy(publisher => publisher.PublisherName)
            .ToListAsync();

        if (id is null) return;
        SelectedPublisher = PublisherIndexData.Publishers.FirstOrDefault(publisher => publisher.ID == id.Value);
        if (SelectedPublisher is not null)
            PublisherIndexData.Books = SelectedPublisher.Books.OrderBy(book => book.Title).ToList();
    }
}

