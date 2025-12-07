using Restaurants.Domain.Repositories;
using Restraurants.Domain.Entities;
using Restraurants.Persistence;
using Restraurants.Persistence.Repositories;

namespace Restaurants.Persistence.Repositories;

internal class DishesRepository : GenericRepository<Dish>, IDishesRepository
{
    private readonly RestraurantDBContext _context;

    public DishesRepository(RestraurantDBContext context) : base(context)
    {
        _context = context;
    }
    //public async Task<int> CreateAsync(Dish entity)
    //{

    //    dbContext.Dishes.Add(entity);
    //    await dbContext.SaveChangesAsync();
    //    return entity.Id;
    //}
    public async Task DeleteAllAsync(IEnumerable<Dish> dishes)
    {
        if (dishes != null && dishes.Any())
        {
            _context.Dishes.RemoveRange(dishes);
            await _context.SaveChangesAsync();
        }
    }
}
