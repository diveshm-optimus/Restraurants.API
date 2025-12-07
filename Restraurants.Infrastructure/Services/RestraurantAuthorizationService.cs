using Microsoft.Extensions.Logging;
using Restraurants.Application.Interfaces;
using Restraurants.Domain.Constants;
using Restraurants.Domain.Entities;


namespace Restraurants.Infrastructure.Services
{
    public class RestraurantAuthorizationService(ILogger<RestraurantAuthorizationService> logger, IUserContext userContext) : IRestraurantAuthorizationService
    {
        public bool Authorize(Restraurant restaurant, ResourceOperation resourceOperation)
        {
            var user = userContext.GetCurrentUser();
            logger.LogInformation("Authorizing user {Email} for operation {Operation} on restaurant {RestaurantId}",
                user?.Email,
                resourceOperation,
                restaurant.Id);

            if (resourceOperation == ResourceOperation.Create ||
               resourceOperation == ResourceOperation.Read)
            {
                logger.LogInformation("Authorization succeeded for operation {Operation}", resourceOperation);
                return true;
            }
            if (resourceOperation == ResourceOperation.Delete && user.IsInRole(UserRole.Admin))
            {
                logger.LogInformation("Authorization succeeded for admin user {Email} for delete operation", user?.Email);
            }
            if ((resourceOperation == ResourceOperation.Create ||
               resourceOperation == ResourceOperation.Delete) && restaurant.OwnerId == user?.Id)
            {
                logger.LogInformation("Authorization succeeded for user {Email} as owner of restaurant {RestaurantId}",
                    user?.Email,
                    restaurant.Id);
                return true;
            }
            return false;
        }
    }
}
