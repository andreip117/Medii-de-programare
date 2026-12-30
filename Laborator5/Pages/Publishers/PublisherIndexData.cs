using MediiProgramareLab2.Models;

namespace MediiProgramareLab2.Pages.Publishers;

public class PublisherIndexData
{
    public IList<Publisher> Publishers { get; set; } = new List<Publisher>();
    public IList<Book> Books { get; set; } = new List<Book>();
}

