using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IDishesRepository: IGenericRepository<Dish>
{
    public Task DeleteAllAsync(IEnumerable<Dish> dishes);
}
