using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using WebAppFinal.Data.Domain;
using WebAppFinal.Models;

namespace WebAppFinal.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser,Role,string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            
        }
        public DbSet<Client> Clients { get; set; } = null!;
        public DbSet<Room> Rooms { get; set; }= null!;
        public DbSet<Reservation> Reservations { get; set; }= null!;
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Room>().HasIndex(r => r.NumberRoom).IsUnique();
        }
    }
}
