using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnoCurveCore.Entities.Order;

namespace TechnoCurveInfrastructure.Data.Config {

    //that main idea from these parts [ Config Folder in this product] is to set relations between related tables in one place rather than in every file to avoid any wrongs or doing mistakes in any file.
    public class OrdersConfiguration : IEntityTypeConfiguration<Orders>
    {

        public void Configure(EntityTypeBuilder<Orders> builder){
            //builder here the represent orders table

            //Every user [order] has one shipping address [one -> one]
            builder.OwnsOne(order => order.shippingAddress, relation => { relation.WithOwner(); });

            //[order] has many order-items [ one -> many ]
            //cascade [ force ] that mean if user remove order request the order item by default removed from our database.
            //cascade [ this approach that defined based on business case ] where
            //we can do another way like change status of this order to be not active!

            //WithOne: that mean if user required many order, every order has relation just about related order items and can not intervene to another order, where every order it handle own request [ operations about it just ]
            builder.HasMany(order => order.orderItems).WithOne().OnDelete(DeleteBehavior.Cascade);

            //to enable accepted enum in database must be convert it into another type like string
            builder.Property(order => order.status)
                .HasConversion(
                status => status.ToString(),
                status => (Status)Enum.Parse(typeof(Status),status)
             );

            //why we needed this part where we set the price column in the table as decimal?
            //answer: to enable accuracy defining to the digit like 18,2
            builder.Property(order => order.subTotal).HasColumnType("decimal(18,2)");

        }
    }
}
