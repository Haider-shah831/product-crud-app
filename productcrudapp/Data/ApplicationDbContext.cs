using Microsoft.EntityFrameworkCore;
using productcrudapp.Models;

namespace productcrudapp.Data;

public class ApplicationDbContext:DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options)
    {

    }
    public DbSet<Product> Products { get; set; }

}
