using Restraurants.Domain.Entities;

namespace Restraurants.Application.Interfaces.Repositories
{
    public interface IRestraurantRepository:IGenericRepository<Restraurant>
    {
        //Task<IEnumerable<Restraurant>> GetAllAsync();
        //Task<Restraurant?> GetByIdAsync(int id);
        //Task<int> CreateAsync(Restraurant entity);
        //Task DeleteAsync(Restraurant entity);
        
        //Task SaveChangesAsync(); // Un-commenting the method signature
    }
}
