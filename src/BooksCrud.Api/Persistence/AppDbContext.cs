using BooksCrud.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksCrud.Api.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }


    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder b)
    {
        
    }
}
