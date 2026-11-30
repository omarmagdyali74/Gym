using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Gym.Entity
{
    public class GymContext: DbContext
    {
        public GymContext(DbContextOptions<GymContext>options):base(options) 
        {

        }
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Membership> memberships {  get; set; }
      
    
    }
}
