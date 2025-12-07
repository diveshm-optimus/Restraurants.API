using AutoMapper;
using Restaurants.Application.Dishes.Commands.CreateDish;
using Restraurants.Domain.Entities;
using System.Runtime.InteropServices;

namespace Restraurants.Application.Features.Dishes.DTOs
{
    public class DishProfile : Profile
    {
        public DishProfile()
        {
            //as the Entities are  simple , it will directly get mapped.
            CreateMap<Dish, DishDTO>();
            CreateMap<CreateDishCommand, Dish>();
        }
    }
}
