using AutoMapper;
using FluentAssertions;
using Restraurants.Application.Features.Restraurants.Command;
using Restraurants.Application.Restraurants.Command;
using Restraurants.Domain.Entities;
namespace Restraurants.Application.Features.Restraurants.DTOs.Tests
{
    public class RestraurantsProfileTests
    {
        private readonly IMapper _mapper;

        public RestraurantsProfileTests()
        {
            var config = new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile<RestraurantsProfile>();
            });
            _mapper = config.CreateMapper();
        }
        [Fact()]
        public void CreateMap_RestraurantToRestraurantDTO_MapsCorrectly()
        {
            //arrange

            var restraurant = new Domain.Entities.Restraurant
            {
                Id = 1,
                Name = "Test Restraurant",
                Description = "Test Description",
                ContactNumber = "1234567890",
                ContactEmail = "testUser2gmail.com",
                HasDelivery = true,
                Address = new Domain.Entities.Address
                {
                    Street = "123 Test St",
                    City = "Test City",
                    PostalCode = "12345"
                },
                Category = "Test Category"
            };

            //act
            var restraurantDTO = _mapper.Map<RestraurantDTO>(restraurant);

            //assert
            restraurantDTO.Should().NotBeNull();
            restraurantDTO.Id.Should().Be(restraurant.Id);
            restraurantDTO.Name.Should().Be(restraurant.Name);
            restraurantDTO.Description.Should().Be(restraurant.Description);
            restraurantDTO.HasDelivery.Should().Be(restraurant.HasDelivery);
            restraurantDTO.Street.Should().Be(restraurant.Address.Street);
            restraurantDTO.City.Should().Be(restraurant.Address.City);
            restraurantDTO.PostalCode.Should().Be(restraurant.Address.PostalCode);
            restraurantDTO.Category.Should().Be(restraurant.Category);
        }

        [Fact()]
        public void CreateMap_ForCreateRestraurantCommandToRestraurant_MapsCorrectly()
        {
            //arrange
            var command = new CreateRestraurantCommand
            {
                Name = "Test Restraurant",
                Description = "Test Description",
                ContactNumber = "1234567890",
                ContactEmail = "testUser2gmail.com",
                HasDelivery = true,
                Street = "123 Test St",
                City = "Test City",
                PostalCode = "12345",
                Category = "Test Category"
            };

            //act
            var restraurant = _mapper.Map<Restraurant>(command);

            //assert
            restraurant.Should().NotBeNull();
            restraurant.Name.Should().Be(command.Name);
            restraurant.Description.Should().Be(command.Description);
            restraurant.HasDelivery.Should().Be(command.HasDelivery);
            restraurant.Address.Street.Should().Be(command.Street);
            restraurant.Address.City.Should().Be(command.City);
            restraurant.Address.PostalCode.Should().Be(command.PostalCode);
            restraurant.Category.Should().Be(command.Category);
        }

        [Fact()]
        public void CreateMap_ForUpdateRestraurantCommandToRestraurant_MapsCorrectly()
        {
            //arrange
            var command = new UpdateRestraurantCommand
            {
                Id = 1,
                Name = "Updated Test Restraurant",
                Description = "Updated Test Description",
                HasDelivery = false,
            };

            //act
            var restraurant = _mapper.Map<Restraurant>(command);

            //assert
            restraurant.Should().NotBeNull();
            restraurant.Name.Should().Be(command.Name);
            restraurant.Description.Should().Be(command.Description);
            restraurant.HasDelivery.Should().Be(command.HasDelivery);
        }
    }
}