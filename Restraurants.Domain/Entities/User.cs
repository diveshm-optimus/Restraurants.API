using Microsoft.AspNetCore.Identity;

namespace Restraurants.Domain.Entities
{
    public class User : IdentityUser
    {
        public DateOnly? DateOfBirth { get; set; }
        public string? Nationality { get; set; }

        public List<Restraurant> OwnedRestraurants { get; set; } = [];
    }
}
