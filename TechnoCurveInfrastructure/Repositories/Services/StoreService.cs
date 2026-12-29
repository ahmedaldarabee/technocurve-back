using Microsoft.EntityFrameworkCore;
using TechnoCurveCore.Services;
using TechnoCurveInfrastructure.Data;

namespace TechnoCurveInfrastructure.Repositories.Services {
    public class StoreService : IStoreService {

        private readonly AppDbContext _context;


        public StoreService(AppDbContext context){
            _context = context;
        }

        public async Task<string> GetStoreFAQInfoAsync(string userQuery){
            var query = this._context.products
                .Include(model => model.Category)
                .AsNoTracking();

            var words = userQuery.Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            query = query.Where(
                    pro => 
                    words.All(
                        key => 
                                 pro.Name.ToLower().Contains(key.ToLower()) ||
                                 pro.Description.ToLower().Contains(key.ToLower())
                             ));

            if (query == null){
                return "Oops, there are no products matched your needs.!";
            }

            var product = await query.FirstOrDefaultAsync();

            return $"Yes, it's exist, where the details be as " +
                $"{product?.Name} with {product?.NewPrice} JOD" +
                $"and old price of if be as {product?.OldPrice} JOD also {product?.Category} category " +
                $"also {product?.Description}";
        }
    }

}
