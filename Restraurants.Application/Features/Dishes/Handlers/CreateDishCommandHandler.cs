using AutoMapper;
using AutoMapper.Configuration.Annotations;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.Commands.CreateDish;
using Restaurants.Domain.Repositories;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Domain.Entities;
using Restraurants.Domain.Exceptions;

namespace Restraurants.Application.Features.Dishes.Handlers;

public class CreateDishCommandHandler(ILogger<CreateDishCommandHandler> logger,
    IRestraurantRepository restaurantsRepository,
    IDishesRepository dishesRepository,
    IMapper mapper) : IRequestHandler<CreateDishCommand, bool>
{
    public async Task<bool> Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating new dish: {@DishRequest}", request);
        var restaurant = await restaurantsRepository.GetByIdAsync(request.RestraurantId);
        if (restaurant == null) throw new NotFoundException(nameof(Restraurant), request.RestraurantId.ToString());

        var dish = mapper.Map<Dish>(request);

        var isCreated = await dishesRepository.CreateAsync(dish);

        return isCreated;

    }
}
