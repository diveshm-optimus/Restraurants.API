using Restraurants.Domain.Constants;
using Restraurants.Domain.Entities;

namespace Restraurants.Application.Interfaces
{
    public interface IRestraurantAuthorizationService
    {
        bool Authorize(Restraurant restaurant, ResourceOperation resourceOperation);
    }
}