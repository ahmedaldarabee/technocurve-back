using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TechnoCurveCore.Entities;

namespace TechnoCurveInfrastructure.Data {
    public class AppDbContext : DbContext {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public virtual DbSet<Category> categories { get; set; }
        public virtual DbSet<Product> products { get; set; }
        public virtual DbSet<Photo> photos { get; set; }

        //add data constrains [ validation side ] - fluent api
        protected override void OnModelCreating(ModelBuilder modelBuilder){
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
