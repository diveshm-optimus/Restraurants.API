using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Domain.Repositories;
using Restaurants.Persistence.Repositories;
using Restraurants.Application.Interfaces;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Domain.Entities;
using Restraurants.Infrastructure.Authorisation;
using Restraurants.Infrastructure.Requirements;
using Restraurants.Infrastructure.Services;
using Restraurants.Persistence.Repositories;
using Restraurants.Persistence.Seedings;
namespace Restraurants.Persistence.Extensions
{
    public static class ServiceClassExtensions
    {
        public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var conn = configuration.GetConnectionString("RestraurantDB");
            //var authConn = configuration.GetConnectionString("RestraurantAuthDb");
            services.AddDbContext<RestraurantDBContext>(options =>
                options.UseSqlServer(conn));

            //seeding service
            services.AddScoped<IRestraurantSeeder, RestraurantSeeder>();

            //stores or register the interfaces for the identity management.
            services.AddIdentityApiEndpoints<User>()
                .AddRoles<IdentityRole>()
                .AddClaimsPrincipalFactory<RestraurantUserClaimsPrincipalFactory>()
                .AddEntityFrameworkStores<RestraurantDBContext>();
            services.AddScoped<IRestraurantRepository, RestraurantsRepository>();
            services.AddScoped<IDishesRepository, DishesRepository>();
            services.AddAuthorizationBuilder()
                .AddPolicy(PolicyNames.HasNationality, builder=> builder.RequireClaim(PolicyNames.HasNationality, "German", "English"))
                .AddPolicy(PolicyNames.MultipleRestaurants, builder=>builder.AddRequirements(new CreatedMultipleRestaurantsRequirement(2)))
                .AddPolicy(PolicyNames.MinimumAge, builder=>builder.AddRequirements(new MinimumAgeRequirement(20)));
            services.AddScoped<IAuthorizationHandler,MinimumAgeRequirementHandler>();
            services.AddScoped<IRestraurantAuthorizationService, RestraurantAuthorizationService>();

        }
    }
}

//services.AddIdentityCore<User>()
//services.AddIdentityCore<RestraurantDbContext>();
//services.AddIdentityCore<User>().AddEntityFrameworkStores<RestraurantDbContext>();



//services.AddIdentityApiEndpoints<User>().AddEntityFrameworkStores<RestraurantDbContext>();

//services.AddIdentityApiEndpoints<User>();