
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnoCurveCore.Entities;

namespace TechnoCurveInfrastructure.Data.Config {
    public class ProductConfiguration : IEntityTypeConfiguration<Product> {
        void IEntityTypeConfiguration<Product>.Configure(EntityTypeBuilder<Product> builder){
            builder.Property(product => product.Name).IsRequired();
            builder.Property(product => product.Description).IsRequired();
            builder.Property(product => product.NewPrice).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(product => product.OldPrice).IsRequired().HasColumnType("decimal(18,2)");


            builder.HasData(new Product { Id = 1, Name = "Test-Product", Description = "Test-Product", CategoryId = 1, NewPrice = 12});
            builder.HasKey(product => product.Id);
        }
    }
}
