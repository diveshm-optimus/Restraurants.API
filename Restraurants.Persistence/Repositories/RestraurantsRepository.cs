using Microsoft.EntityFrameworkCore;
using Restraurants.Domain.Entities;
using Restraurants.Application.Interfaces.Repositories;

namespace Restraurants.Persistence.Repositories
{
    internal class RestraurantsRepository : GenericRepository<Restraurant>, IRestraurantRepository
    {

        public RestraurantsRepository(RestraurantDBContext context) :base(context)
        {
            
        }
        //public async Task<IEnumerable<Restraurant>> GetAllAsync()
        //{
        //    var restraurants = await dbContext.Restraurants.
        //    Include(r => r.Dishes).ToListAsync();
        //    return restraurants;
        //}

        //public async Task<Restraurant?> GetByIdAsync(int id)
        //{
        //    var restraurant = await dbContext.Restraurants
        //        .Include(r => r.Dishes)
        //        .FirstOrDefaultAsync(x => x.Id == id);
        //    return restraurant;
        //}

        //public async Task<int> CreateAsync(Restraurant entity)
        //{
        //    await dbContext.Restraurants.AddAsync(entity);
        //    await dbContext.SaveChangesAsync();

        //    return entity.Id;
        //}

        //public async Task DeleteAsync(Restraurant entity)
        //{
        //    dbContext.Restraurants.Remove(entity);
        //    await dbContext.SaveChangesAsync();
        //}

        ////Task IRestraurantRepository.SaveChanges()
        ////{
        ////    throw new NotImplementedException();
        ////}
        //public async Task SaveChangesAsync() => await dbContext.SaveChangesAsync();
        //public int SaveChanges() => dbContext.SaveChanges();
    }
}
