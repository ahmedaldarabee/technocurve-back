using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnoCurveCore.Entities.Order;

namespace TechnoCurveInfrastructure.Data.Config {
    public class OrderItemsConfiguration : IEntityTypeConfiguration<OrderItem>{
        public void Configure(EntityTypeBuilder<OrderItem> builder){
            builder.Property(item => item.Price).HasColumnType("decimal(18,2)");
        }
    }
}
