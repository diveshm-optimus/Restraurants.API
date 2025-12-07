
using System.ComponentModel.DataAnnotations;

namespace Restraurants.Domain.Entities
{
    public class Restraurant
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Category { get; set; } = default!;
        public string? ContactNumber { get; set; }
        public string? ContactEmail { get; set; }
        public bool HasDelivery { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

        public Address? Address { get; set; } = new ();
        public List<Dish> Dishes { get; set; } = new();
        public User Owner { get; set; } = default!;
        public string OwnerId { get; set; } = default!;
    }
}
