using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Dishes.Commands.CreateDish;
using Restaurants.Application.Dishes.Queries.GetDishByIdForRestaurant;
using Restaurants.Application.Dishes.Queries.GetDishesForRestaurant;
using Restraurants.Application.Features.Dishes.Commands.DeleteDish;
using Restraurants.Application.Features.Dishes.DTOs;

namespace Restraurants.API.Controllers
{
    [Route("api/restraurant/{restraurantId}/dishes")]
    [ApiController]
    public class DishesController(IMediator mediatr) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateDish([FromRoute] int restraurantId, CreateDishCommand command)
        {
            var dishId = command.RestraurantId = restraurantId;
            var userid = User.Identity?.Name;
            var isCreated = await mediatr.Send(command);

            return isCreated ? Created() : BadRequest();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DishDTO>>> GetAllForRestaurant([FromRoute] int restraurantId)
        {
            var dishes = await mediatr.Send(new GetDishesForRestaurantQuery(restraurantId));
            return Ok(dishes);
        }

        [HttpGet("{dishId}")]
        public async Task<ActionResult<DishDTO>> GetByIdForRestaurant([FromRoute] int restraurantId, [FromRoute] int dishId)
        {
            var dish = await mediatr.Send(new GetDishByIdForRestaurantQuery(restraurantId, dishId));
            return Ok(dish);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAllDishforRestraurant([FromRoute] int restraurantId)
        {
            await mediatr.Send(new DeleteAllDishesForRestaurantCommand(restraurantId));
            return NoContent();
        }
    }
}
