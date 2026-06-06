// using MovieRatingAPI.Data;
using Microsoft.EntityFrameworkCore;
// using MovieRatingAPI.Data.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Delivery_Management_System.Models;

namespace Delivery_Management_System.DataBase
{
    /// <summary>
    /// Provides the Entity Framework Core database context for the delivery system.
    /// </summary>
    public class DataContext : IdentityDbContext<AppUser>
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

     
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Customer> Customers { get; set; }  
        public DbSet<Delivery> Deliveries { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision

            // relationships
            modelBuilder.Entity<Orders>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId);
               
                modelBuilder.Entity<Orders>()
                .HasOne(o => o.Delivery)
                .WithOne(d => d.Order)
                .HasForeignKey<Delivery>(d => d.OrderId);

                // delivery and driver
                modelBuilder.Entity<Delivery>()
                .HasOne(d => d.Driver)
                .WithMany(dr => dr.Deliveries)
                .HasForeignKey(d => d.DriverId);

                


        }
    }
}