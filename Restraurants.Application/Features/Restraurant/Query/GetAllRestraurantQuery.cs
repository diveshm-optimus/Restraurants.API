using MediatR;
using Restraurants.Application.Features.Restraurants.DTOs;

namespace Restraurants.Application.Features.Restraurants.Query
{
    public class GetAllRestraurantQuery : IRequest<IEnumerable<RestraurantDTO>>
    {


    }
}