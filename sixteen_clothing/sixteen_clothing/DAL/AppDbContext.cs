using Microsoft.EntityFrameworkCore;
using sixteen_clothing.Models;

namespace sixteen_clothing.DAL;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> optionsBuilder) : base(optionsBuilder)
    {

    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Slide> Sliders { get; set; }

}
