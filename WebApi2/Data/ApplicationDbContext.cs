using Microsoft.EntityFrameworkCore;
using WebApi2.Models;

namespace WebApi2.Data
{
    public class ApplicationDbContext:DbContext 

    {
     public ApplicationDbContext (DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

     public DbSet<Category> Categories { get; set; }


    }
}
