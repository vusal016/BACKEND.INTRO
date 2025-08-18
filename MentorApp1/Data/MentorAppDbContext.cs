using MentorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace MentorApp1.Data
{
    public class MentorAppDbContext:DbContext
    {
        public MentorAppDbContext(DbContextOptions options) : base(options)
        {

        }

      
        public DbSet <Hero> Heroes{ get; set; }
         

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            base.OnConfiguring(optionsBuilder);
        }

    }
}
