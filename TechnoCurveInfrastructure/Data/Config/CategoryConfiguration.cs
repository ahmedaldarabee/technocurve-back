
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnoCurveCore.Entities;

namespace TechnoCurveInfrastructure.Data.Config {
    public class CategoryConfiguration : IEntityTypeConfiguration<Category> {
        void IEntityTypeConfiguration<Category>.Configure(EntityTypeBuilder<Category> builder) {
            builder.Property(category => category.Id).IsRequired();
            builder.Property(category => category.Name).IsRequired().HasMaxLength(30);
            
            builder.HasData(new Category { Id = 1, Name = "Test-Category", Description = "Test-Category" });
            builder.HasKey(category => category.Id);
        }
    }
}
