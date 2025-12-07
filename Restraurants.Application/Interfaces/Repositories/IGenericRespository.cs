namespace Restraurants.Application.Interfaces.Repositories
{
    using System.Linq;
    using System.Linq.Expressions;

    public interface IGenericRepository<T> where T : class
    {
        //public Task<IEnumerable<T>> GetAllAsync();
        public Task<bool> CreateAsync(T Entity);
        public Task<bool> UpdateAsync(T Entity);
        //public Task<T> GetByIdAsync(int id);
        public Task<bool> DeleteAsync(T entity);
        // Query-shaping delegate overloads (intended for includes/composition, not filtering)
        public Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? queryShaper = null);
        public Task<T> GetByIdAsync(int id, Func<IQueryable<T>, IQueryable<T>>? queryShaper =null);
    }
}
