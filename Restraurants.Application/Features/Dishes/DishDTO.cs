using Restraurants.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace Restraurants.Application.Features.Dishes.DTOs
{
    public class DishDTO
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        //public int Price { get; set; }
        public int? KiloCalories { get; set; }

        //public int  RestraurantId { get; set; }

        //public static DishDTO FromEntity(Dish dishes)
        //{
        //    return new DishDTO()
        //    {
        //        Id = dishes.Id,
        //        Name = dishes.Name,
        //        Description = dishes.Description,
        //        KiloCalories = dishes.KiloCalories,
        //        //RestraurantId = dishes.RestraurantId
        //    };
        //}

    }
}
