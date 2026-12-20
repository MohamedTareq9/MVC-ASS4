using Microsoft.EntityFrameworkCore;
using MVC_ASS2.Entites;

namespace MVC_ASS2.Contexts
{
    public class GymDbContext:DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
            
        }

        //override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=True;TrustServerCertificate=True");
        //}
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
        }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }

       public DbSet<Membership> Memberships { get; set; }
  
       public DbSet<Plans> Plans { get; set; }
   
       public DbSet<Session> Sessions { get; set; }
    }

}
