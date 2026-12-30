using MediiProgramareLab2.Models;
using Microsoft.EntityFrameworkCore;

namespace MediiProgramareLab2.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Borrowing> Borrowings => Set<Borrowing>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BookCategory> BookCategories => Set<BookCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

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
            new Book { ID = 2, Title = "Întâmplări din grădina mea", AuthorID = 2, PublisherID = 3, Price = 42.50m, PublishingDate = new DateTime(1980, 1, 1) },
            new Book { ID = 3, Title = "Cele patru anotimpuri", AuthorID = 2, PublisherID = 2, Price = 39.00m, PublishingDate = new DateTime(1977, 1, 1) }
        );
        modelBuilder.Entity<Category>().HasData(
            new Category { ID = 1, CategoryName = "Clasică" },
            new Category { ID = 2, CategoryName = "Literatură română" },
            new Category { ID = 3, CategoryName = "Poezie" }
        );
        modelBuilder.Entity<BookCategory>().HasData(
            new BookCategory { ID = 1, BookID = 1, CategoryID = 1 },
            new BookCategory { ID = 2, BookID = 1, CategoryID = 2 },
            new BookCategory { ID = 3, BookID = 2, CategoryID = 3 },
            new BookCategory { ID = 4, BookID = 3, CategoryID = 2 }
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

        modelBuilder.Entity<BookCategory>()
            .HasOne(link => link.Book)
            .WithMany(book => book.BookCategories)
            .HasForeignKey(link => link.BookID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BookCategory>()
            .HasOne(link => link.Category)
            .WithMany(category => category.BookCategories)
            .HasForeignKey(link => link.CategoryID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BookCategory>()
            .HasIndex(link => new { link.BookID, link.CategoryID })
            .IsUnique();
    }
}

