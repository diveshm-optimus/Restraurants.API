using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restraurants.Application.Features.Restraurants.Command;
using Restraurants.Application.Features.Restraurants.DTOs;
using Restraurants.Application.Features.Restraurants.Query;
using Restraurants.Application.Restraurants.Command;
using Restraurants.Application.Restraurants.Query;
using Restraurants.Domain.Constants;
using Restraurants.Infrastructure.Authorisation;

namespace RestraurantExample.Controllers
{
    [ApiController] // this keyword provides the model validation automatically
    [Route("api/restraurants")]
    [Authorize]
   
    public class RestraurantController(IMediator mediatr) : ControllerBase
    {
        [HttpGet]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<RestraurantDTO>))]
        //i have set the minimum age as 20 for now.
        [Authorize(Policy = PolicyNames.MinimumAge)]
        public async Task<ActionResult<IEnumerable<RestraurantDTO>>> Restraurants_GetAsync()
        {
            //var restraurants = await restraurantService.GetAllAsync();
            var restraurants = await mediatr.Send(new GetAllRestraurantQuery());
            return Ok(restraurants);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = PolicyNames.HasNationality)]
        public async Task<IActionResult> GetByRestraurantId([FromRoute] int id)
        {
            //var restraurants = await restraurantService.GetByIdAsync(id);
            var restraurants = await mediatr.Send(new GetRestraurantByIdQuery(id));


            if (restraurants == null)
            {
                return NotFound();
            }
            return Ok(restraurants);

        }

        [HttpDelete("/delete/{id}")]
        public async Task<IActionResult> DeleteRestraurantById([FromRoute] int id)
        {
            //var restraurants = await restraurantservice.GetById(id);
            var isDeleted = await mediatr.Send(new DeleteRestraurantCommand(id));


            if (isDeleted)
            {
                return NoContent();
            }
            return NotFound();
        }

        [HttpPatch("/update/{id}")]
        public async Task<IActionResult> UpdateRestraurantById([FromRoute] int id, UpdateRestraurantCommand command)
        {
            command.Id = id;
            //var restraurants = await restraurantservice.GetById(id);
            var isUpdated = await mediatr.Send(command);

            if (isUpdated)
            {
                return NoContent();
            }
            return NotFound();
        }


        [HttpPost("create")]
        [Authorize(Roles = UserRole.Owner)]
        public async Task<IActionResult> CreateRestraurantAsync([FromBody] CreateRestraurantCommand request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //var restraurants = await restraurantservice.GetById(id);
            //int id = await restraurantService.CreateAsync(request);
            var isCreated = await mediatr.Send(request);

            //if (restraurants == null)
            //{
            //    return NotFound();
            //}
            return isCreated ? Created() : BadRequest();
        }
    }
}
