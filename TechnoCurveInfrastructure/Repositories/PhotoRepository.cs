using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;
using TechnoCurveInfrastructure.Data;

namespace TechnoCurveInfrastructure.Repositories {
    public class PhotoRepository : GenericRepository<Photo>, IPhotoRepository {
        public PhotoRepository(AppDbContext appDbContext) : base(appDbContext) {
        }
    }
}
