using Restraurants.API.Extensions;
using Restraurants.API.Middlewares;
using Restraurants.Application.Extensions;
using Restraurants.Domain.Entities;
using Restraurants.Persistence.Extensions;
using Restraurants.Persistence.Seedings;
//using Microsoft.OpenApi.Models;
var builder = WebApplication.CreateBuilder(args);


builder.AddPresentation();
//builder.Services.AddDbContext<RestraurantDBContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddApplication();

//builder.Host.UseSerilog((context, configuration) =>
//configuration.MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
//.MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Information).WriteTo.File("Logs/RestraurantsAppLogs.txt", rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true));

//builder.Host.UseSerilog((context, configuration) =>
//configuration.ReadFrom.Configuration(context.Configuration));

var app = builder.Build();

//now the app is build using teh dependency injection container

var scope = app.Services.CreateScope();
var seeder = scope.ServiceProvider.GetRequiredService<IRestraurantSeeder>();

await seeder.Seed();

// Configure the HTTP request pipeline.
//app.UseSerilogRequestLogging();

// Swagger UI setup
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Restraurants API v1");
//        // c.RoutePrefix = string.Empty; // Uncomment to serve at root
//    });
//}
//else
//{
//    // Enable Swagger in non-development if desired
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseMiddleware<TimeLoggingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();
app.MapGroup("/api/identity").MapIdentityApi<User>();
app.UseHttpsRedirection();
//app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();