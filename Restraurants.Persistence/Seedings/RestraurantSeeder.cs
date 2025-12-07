
using Microsoft.AspNetCore.Identity;
using Restraurants.Domain.Constants;
using Restraurants.Domain.Entities;
namespace Restraurants.Persistence.Seedings
{
    internal class RestraurantSeeder(RestraurantDBContext dbContext) : IRestraurantSeeder
    {
        public async Task Seed()
        {
            if (await dbContext.Database.CanConnectAsync())
            {
                // if the restraurants tabble is empty then only seed the data 
                if (!dbContext.Restraurants.Any())
                {
                    var Restraurant = GetRestraurants();
                    await dbContext.Restraurants.AddRangeAsync(Restraurant);
                    await dbContext.SaveChangesAsync();
                }

                if (!dbContext.Dishes.Any())
                {
                    var Dishes = GetDishes();
                    await dbContext.Dishes.AddRangeAsync(Dishes);
                    await dbContext.SaveChangesAsync();
                }

                if (!dbContext.Roles.Any())
                {
                    var roles = GetRoles();
                    await dbContext.Roles.AddRangeAsync(roles);
                    await dbContext.SaveChangesAsync();
                }
            }
            //if(await dbContext.Database.CanConnectAsync())
            //{
                // if the dishes tabble is empty then only seed the data 
 
            //}
        }
        private IEnumerable<Restraurant> GetRestraurants()
        {
            List<Restraurant> restraurants = [new Restraurant() {
                Name="McD",
                Category="Fastfoood",
                Description="Seed entry",
                ContactEmail="@connect.com",
                HasDelivery=true,
                ContactNumber = "6396930688",
                Address= new Address(){
                    City="dehradun",
                    Street="LakhiBagh",
                    PostalCode="248001"
                },
            }];
            return restraurants;
        }

        private IEnumerable<Dish> GetDishes()
        {
            List<Dish> dishes = [new Dish(){
                Name="Burger",
                Description="Seed Dish",
                Price=99,
                KiloCalories=300,
                RestraurantId=4,
            }];
            return dishes;
        }

        private IEnumerable<IdentityRole> GetRoles()
        {
            List<IdentityRole> roles = 
            [
               new ( UserRole.Owner ){ 
               NormalizedName = UserRole.Owner.ToUpper()
               },
                new ( UserRole.Admin ){ 
               NormalizedName = UserRole.Admin.ToUpper()
               },
                new ( UserRole.User ){ 
               NormalizedName = UserRole.User.ToUpper()
               }
            ];
            return roles;
        }
    }
}
