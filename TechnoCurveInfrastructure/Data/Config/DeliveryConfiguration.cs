using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnoCurveCore.Entities.Order;

namespace TechnoCurveInfrastructure.Data.Config {
    public class DeliveryConfiguration : IEntityTypeConfiguration<DeliveryWay>
    {
        public void Configure(EntityTypeBuilder<DeliveryWay> builder){
            builder.Property(item => item.Price).HasColumnType("decimal(18,2)");
            builder.HasData(
               new DeliveryWay{
                   Id = 1,
                   DeliveryTime = "take one weak",
                   Description ="best store in the world.",
                   Name="Ahmed Al Darabee",
                   Price=122
               },
                new DeliveryWay{
                    Id = 2,
                    DeliveryTime = "take one to two weak",
                    Description = "best store in the world.",
                    Name = "Ahmed Al Darabee",
                    Price = 182
                }
            );
        }
    }
}
