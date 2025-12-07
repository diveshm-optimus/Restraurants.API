using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restraurants.Application.Features.Dishes.DTOs;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Domain.Entities;
using Restraurants.Domain.Exceptions;

namespace Restaurants.Application.Dishes.Queries.GetDishesForRestaurant;

public class GetDishesForRestaurantQueryHandler(ILogger<GetDishesForRestaurantQueryHandler> logger,
    IRestraurantRepository restaurantsRepository,
    IMapper mapper) : IRequestHandler<GetDishesForRestaurantQuery, IEnumerable<DishDTO>>
{
    public async Task<IEnumerable<DishDTO>> Handle(GetDishesForRestaurantQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving dishes for restaurant with id: {RestaurantId}", request.RestaurantId);
        Func<IQueryable<Restraurant>, IQueryable<Restraurant>>? laodFunctions = x => x.Include(r=> r.Dishes);
        var restaurant = await restaurantsRepository.GetByIdAsync(request.RestaurantId, laodFunctions);

        if (restaurant == null) throw new NotFoundException(nameof(Restraurant), request.RestaurantId.ToString());

        var results = mapper.Map<IEnumerable<DishDTO>>(restaurant.Dishes);

        return results;
    }
}
