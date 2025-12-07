using AutoMapper;
using Restraurants.Application.Features.Restraurants.Command;
using Restraurants.Application.Features.Restraurants.DTOs;
using Restraurants.Application.Restraurants.Command;
using Restraurants.Domain.Entities;

//using AutoMapper.Configuration.Annotations;
namespace Restraurants.Application.Features.Restraurants.DTOs
{
    public class RestraurantsProfile : Profile
    {

        public RestraurantsProfile()
        {
            CreateMap<UpdateRestraurantCommand, Restraurant>();

            //CreateMap<CreateRestraurantDTO, Restraurant>(). --> instaed we have used the command dto
            //    ForMember(d => d.Address, opt => opt.MapFrom(
            //        src => new Address
            //        {
            //            City = src.City,
            //            PostalCode = src.PostalCode,
            //            Street = src.Street,
            //        }
            //        ));

            CreateMap<CreateRestraurantCommand, Restraurant>().
            ForMember(d => d.Address, opt => opt.MapFrom(
                src => new Address
                {
                    City = src.City,
                    PostalCode = src.PostalCode,
                    Street = src.Street,
                }
                ));

            //source -> destination

            CreateMap<Restraurant, RestraurantDTO>()
             .ForMember(d => d.City, opt => opt.MapFrom(src => src.Address == null ? null : src.Address.City))
             .ForMember(d => d.Street, opt => opt.MapFrom(src => src.Address == null ? null : src.Address.Street))
             .ForMember(d => d.PostalCode, opt => opt.MapFrom(src => src.Address == null ? null : src.Address.PostalCode))
             .ForMember(d => d.Dishes, opt => opt.MapFrom(src => src.Dishes));

        }

    }
}
