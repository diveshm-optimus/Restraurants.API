using Microsoft.OpenApi.Models;
using Restraurants.API.Middlewares;

namespace Restraurants.API.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
         public static void AddPresentation(this WebApplicationBuilder builder)
        {
            // Add your custom services here
            builder.Services.AddAuthentication();
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(
            c =>
            {
                c.AddSecurityDefinition(
                    "bearerAuth", new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                    });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                        {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "bearerAuth"
                        }
                    },
                    new List<string>()
                }
                        });
            });

            builder.Services.AddScoped<ErrorHandlingMiddleware>();
            builder.Services.AddScoped<TimeLoggingMiddleware>();
        }
    }
}
