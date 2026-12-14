using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;
using MVC_GYM_WEB.Entities;

namespace MVC_GYM_WEB.Contexts
{
    public class GymDbContext : DbContext
    {



        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }
        



        public DbSet<Member> Members { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
      






        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
           
        }

    }
}
