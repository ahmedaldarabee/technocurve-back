using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TechnoCurveCore.Interfaces;
using TechnoCurveInfrastructure.Data;

namespace TechnoCurveInfrastructure.Repositories {
    public class GenericRepository<T> : IGenericRepository<T> where T: class {

        private readonly AppDbContext _context;

        //ctor to create constructor
        public GenericRepository(AppDbContext appDbContext){
            _context = appDbContext;
        }

        public async Task AddAsync(T entity){
            await _context.Set<T>().AddAsync(entity!);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAsync() => await _context.Set<T>().CountAsync();

        public async Task DeleteByIdAsync(int id){
            var entity = await _context.Set<T>().FindAsync(id);
            _context.Set<T>().Remove(entity!);
            await _context.SaveChangesAsync();
        }

        //[ AsNoTracking ]: Lighter in memory and faster in querying when we don't need to track changes
        public async Task<IReadOnlyList<T>> GetAllAsync() => 
            await _context.Set<T>().AsNoTracking().ToListAsync();

        //[] that mean: get all tables that have relation with T table, ex:
        //if category have a relation with product and photo and ... tables, get all of these tables.

        //Expression like : GetAllAsync(c => c.Products);
        public async Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] includes){

            var query = _context.Set<T>().AsNoTracking().AsQueryable();
            
            //Load any associated tables Navigation Properties
            foreach (var item in includes){
                query = query.Include(item);
            }
            return await query.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id) {
            var entity = await _context.Set<T>().FindAsync(id);
            return entity;
        }

  
        public async Task<T> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes){
            var query = _context.Set<T>().AsQueryable();

            foreach (var item in includes){
                query = query.Include(item);
            }

            var entity = await query.FirstOrDefaultAsync(que => EF.Property<int>(que, "Id") == id);
            return entity;
        }

        public async Task UpdateAsync(T entity){
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
