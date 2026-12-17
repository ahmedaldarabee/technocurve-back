
using System.Linq.Expressions;

namespace TechnoCurveCore.Interfaces {
    public interface IGenericRepository<T> where T : class {
        Task<IReadOnlyList<T>> GetAll();
        Task<IReadOnlyList<T>> GetAll(params Expression<Func<T, object>>[] includes);
        
        Task<T> GetById(int id);
        Task<T> GetById(int id , params Expression<Func<T, object>>[] includes);
        
        Task Add(T entity);
        Task Update(T entity);
        Task DeleteById(int id);

        Task<int> Count();
    }
}
