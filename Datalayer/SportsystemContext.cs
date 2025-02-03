using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datalayer
{
    public class SportsystemContext : DbContext
    {
        
        // Override connection to the SQL database
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
               .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Sportsystem;Integrated Security=True");
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<Coach> Coaches { get; set; }
        

        
    }
}
