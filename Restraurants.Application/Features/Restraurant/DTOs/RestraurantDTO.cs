using Restraurants.Application.Features.Dishes.DTOs;
using Restraurants.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Restraurants.Application.Features.Restraurants.DTOs
{
    public class RestraurantDTO
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Category { get; set; } = default!;
        public bool HasDelivery { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Street { get; set; }
        public List<DishDTO> Dishes { get; set; } = [];
        //public static RestraurantDTO? FromEntity(Restraurant? r)
        //{

        //    if (r == null) return null;
        //    return new RestraurantDTO()
        //    {
        //        Category = r.Category,
        //        Name = r.Name,
        //        Description = r.Description,
        //        City = r.Address?.City,
        //        PostalCode = r.Address?.PostalCode,
        //        Street = r.Address?.Street,
        //        Id = r.Id,
        //        HasDelivery = r.HasDelivery,
        //        Dishes = r.Dishes.Select(DishDTO.FromEntity).ToList(),
        //    };
        //}
    }
}
