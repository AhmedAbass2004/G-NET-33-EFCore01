using ER1.Models;
using Microsoft.EntityFrameworkCore;

namespace ER1;

public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=ReadMoreBooksDB;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }
}
