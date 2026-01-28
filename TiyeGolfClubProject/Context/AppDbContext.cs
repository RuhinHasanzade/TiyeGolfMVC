using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TiyeGolfClubProject.Models;

namespace TiyeGolfClubProject.Context
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public DbSet<Location> Locations { get; set; }
        public DbSet<Event> Events { get; set; }
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);
        }
    }
}
