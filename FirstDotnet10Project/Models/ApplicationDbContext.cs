using Microsoft.EntityFrameworkCore;

namespace FirstDotnet10Project.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {
        }


        public DbSet<Students> Students {  get; set; }
       
        }
    }

