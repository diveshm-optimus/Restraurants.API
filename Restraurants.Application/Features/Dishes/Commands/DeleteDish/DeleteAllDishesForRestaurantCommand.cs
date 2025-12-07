using MediatR;

namespace Restraurants.Application.Features.Dishes.Commands.DeleteDish
{
    public class DeleteAllDishesForRestaurantCommand(int restraurantId) : IRequest
    {
        public int RestaurantId { get; set; } = restraurantId;
    }
}
