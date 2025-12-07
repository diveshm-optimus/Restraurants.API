using System.ComponentModel.DataAnnotations;

namespace Restraurants.Application.Features.Restraurants.DTOs
{
    public class CreateRestraurantDTO
    {
        //[StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Category { get; set; } = default!;

        [Phone(ErrorMessage ="please enter a valid contact number")]
        public string? ContactNumber { get; set; }
        public string? ContactEmail { get; set; }
        public bool HasDelivery { get; set; }

        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Street { get; set; }

    }
}
