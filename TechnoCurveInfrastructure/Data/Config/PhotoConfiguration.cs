using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnoCurveCore.Entities;

namespace TechnoCurveInfrastructure.Data.Config
{
    public class PhotoConfiguration : IEntityTypeConfiguration<Photo> {
        void IEntityTypeConfiguration<Photo>.Configure(EntityTypeBuilder<Photo> builder) {
            builder.HasData(new Photo { Id=3, ImgName="test-photo", productId=1});
        }
    }
}
