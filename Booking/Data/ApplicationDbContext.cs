using System.Collections.Generic;
using Restaurant.Data;
using Restaurant.Models;
using Microsoft.EntityFrameworkCore;

namespace Restaurant.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Table> Tables { get; set; }
        public DbSet<Restaurant.Models.Booking> Bookings { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Table>()
                .HasAlternateKey(t => t.TableNumber);

            modelBuilder.Entity<Restaurant.Models.Booking>()
                .HasOne(b => b.Table) 
                .WithMany(t => t.Bookings)
                .HasPrincipalKey(t => t.TableNumber) 
                .HasForeignKey(b => b.TableNumber);   
        }
    }
}
