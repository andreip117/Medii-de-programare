using MediiProgramareLab2.Models;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Publisher> Publishers => Set<Publisher>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Sample rows make the required CRUD and relationship examples ready to test.
        modelBuilder.Entity<Author>().HasData(
            new Author { ID = 1, FirstName = "Ion", LastName = "Creangă" },
            new Author { ID = 2, FirstName = "Ana", LastName = "Blandiana" }
        );
        modelBuilder.Entity<Publisher>().HasData(
            new Publisher { ID = 1, PublisherName = "Humanitas" },
            new Publisher { ID = 2, PublisherName = "Nemira" },
            new Publisher { ID = 3, PublisherName = "Arthur" }
        );
        modelBuilder.Entity<Book>().HasData(
            new Book { ID = 1, Title = "Amintiri din copilărie", AuthorID = 1, PublisherID = 1, Price = 35.00m, PublishingDate = new DateTime(1892, 1, 1) },
            new Book { ID = 2, Title = "Întâmplări din grădina mea", AuthorID = 2, PublisherID = 3, Price = 42.50m, PublishingDate = new DateTime(1980, 1, 1) }
        );

        modelBuilder.Entity<Book>()
            .HasOne(book => book.Author)
            .WithMany(author => author.Books)
            .HasForeignKey(book => book.AuthorID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Book>()
            .HasOne(book => book.Publisher)
            .WithMany(publisher => publisher.Books)
            .HasForeignKey(book => book.PublisherID)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
