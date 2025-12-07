using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repositories;
using Restraurants.Application.Features.Dishes.Commands.DeleteDish;
using Restraurants.Application.Interfaces;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Domain.Constants;
using Restraurants.Domain.Entities;
using Restraurants.Domain.Exceptions;

namespace Restraurants.Application.Features.Dishes.Handlers
{
    public class DeleteDishCommandHandler(ILogger<DeleteDishCommandHandler> logger, IRestraurantRepository restraurantRepository, IDishesRepository dishesRepository, IRestraurantAuthorizationService restraurantAuthorizationService) : IRequestHandler<DeleteAllDishesForRestaurantCommand>
    {
        public async Task Handle(DeleteAllDishesForRestaurantCommand request, CancellationToken cancellationToken)
        {
            Func<IQueryable<Restraurant>, IQueryable<Restraurant>> loadRelations = q => q
                .Include(r => r.Dishes);
            logger.LogInformation("Deleting all dishes for restaurant with id: {RestaurantId}", request.RestaurantId);
            var restraurant = await restraurantRepository.GetByIdAsync(request.RestaurantId, loadRelations);
            if (restraurant == null)
            {
                throw new NotFoundException(nameof(Restraurant), request.RestaurantId.ToString());
            }
            if(!restraurantAuthorizationService.Authorize(restraurant, ResourceOperation.Update))
            {
                throw new ForbidException();
            }

            await dishesRepository.DeleteAllAsync(restraurant.Dishes);
        }
    }

}
