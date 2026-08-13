using EFCore01.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCore01;

public class EFCore01DbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost\\MSSQLSERVER4;Database=EFCore01;Trusted_Connection=True;TrustServerCertificate=True");
    }
    
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Category> Categories { get; set; }
}