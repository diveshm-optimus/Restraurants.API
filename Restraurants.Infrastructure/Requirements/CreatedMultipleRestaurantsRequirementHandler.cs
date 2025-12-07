using Microsoft.AspNetCore.Authorization;
using Restraurants.Application.Interfaces;
using Restraurants.Application.Interfaces.Repositories;

namespace Restraurants.Infrastructure.Requirements
{
    internal class CreatedMultipleRestaurantsRequirementHandler(IRestraurantRepository restaurantsRepository,
     IUserContext userContext) : AuthorizationHandler<CreatedMultipleRestaurantsRequirement>
    {
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,
            CreatedMultipleRestaurantsRequirement requirement)
        {
            var currentUser = userContext.GetCurrentUser();

            var restaurants = await restaurantsRepository.GetAllAsync();

            var userRestaurantsCreated = restaurants.Count(r => r.OwnerId == currentUser!.Id);

            if (userRestaurantsCreated >= requirement.MinimumRestaurantsCreated)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }
        }
    }
}
