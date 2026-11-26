using TechnoCurveCore.Entities;
using TechnoCurveInfrastructure.Data;

namespace TechnoCurveInfrastructure.Repositories {
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository {
        public CategoryRepository(AppDbContext appDbContext) : base(appDbContext){

        }
    }
}
