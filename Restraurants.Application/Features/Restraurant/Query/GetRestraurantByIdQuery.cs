using MediatR;
using Restraurants.Application.Features.Restraurants.DTOs;

namespace Restraurants.Application.Restraurants.Query
{
    public class GetRestraurantByIdQuery : IRequest<RestraurantDTO?>
    {
        public int Id { get; set; }
        public GetRestraurantByIdQuery(int id)
        {
            Id = id;
        }
    }
}
