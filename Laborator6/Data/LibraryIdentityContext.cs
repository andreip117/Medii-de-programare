using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace MediiProgramareLab2.Data;
public class LibraryIdentityContext(DbContextOptions<LibraryIdentityContext> options) : IdentityDbContext(options) { }
