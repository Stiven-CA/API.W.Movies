using API.W.Movies.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace API.W.Movies.DAL
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        //Todos los DBSets - las nuevas tablas

        public DbSet<Category> Categories { get; set; }

        public DbSet<Movie> Movies { get; set; }

    }
}
