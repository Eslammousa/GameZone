using GameZone.Core.Domain.Entities;
using GameZone.Core.Domain.IdentityEntities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Infrastructure.Data.DBContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {

        public DbSet<Game> Games { get; set; }
        public DbSet<GameDevice> GamesDevices { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Favorite> Favorites { get; set; }


        // when you take object of ApplicationDbContext this constructor will be called and option will be passed from the Program.cs file
        // options it has the connection string and type database and other configurations for the database
        // :base(options) means that the options will be passed to the base class constructor DbContext
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


        // OnModelCreating is a function use it to set relationships, keys, constraints, seed data in models before Create table 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 
            base.OnModelCreating(modelBuilder); // Runs basic EF Core device settings in base class ( DbContext) before we add our settings

            // Apply all configurations from the assembly where ApplicationDbContext is located
            // This will look for all classes that implement IEntityTypeConfiguration<T> and apply their configurations
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        }
    }
}
