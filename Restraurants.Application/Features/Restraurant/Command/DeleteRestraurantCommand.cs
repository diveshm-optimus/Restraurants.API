using MediatR;

namespace Restraurants.Application.Restraurants.Command
{
    public class DeleteRestraurantCommand(int id) : IRequest<bool>
    {
        public int Id { get; } = id;
    }
}
