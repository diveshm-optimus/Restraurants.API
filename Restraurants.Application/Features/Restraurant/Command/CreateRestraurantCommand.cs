using MediatR;

namespace Restraurants.Application.Features.Restraurants.Command
{
    public class CreateRestraurantCommand : IRequest<bool>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Category { get; set; } = default!;
        public string? ContactNumber { get; set; }
        public string? ContactEmail { get; set; }
        public bool HasDelivery { get; set; }

        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Street { get; set; }

        //public DateTime UpdatedAtUtc { get; set; }
    }
}
