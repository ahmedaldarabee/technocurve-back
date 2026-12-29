using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Entities.AI;
using TechnoCurveCore.Entities.Order;

namespace TechnoCurveInfrastructure.Data {
    public class AppDbContext : IdentityDbContext<AppUser> {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public virtual DbSet<Category> categories { get; set; }//correct syntax: Categories, and same idea to another parts
        public virtual DbSet<Product> products { get; set; }
        public virtual DbSet<Photo> photos { get; set; }
        public virtual DbSet<Address> Addresses { get; set; }
        public virtual DbSet<Orders> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<DeliveryWay> DeliveryWays { get; set; }
        public virtual DbSet<StoreFAQ> StoreFAQs { get; set; }

        //add data constrains [ validation side ] - fluent api
        //automatic add configurations that we added [ define relations between table in one place ] from IEntityTypeConfiguration
        protected override void OnModelCreating(ModelBuilder modelBuilder){
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
