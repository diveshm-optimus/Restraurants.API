using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restraurants.Application.Features.Users.Commands.UpdateUserDetails;
using Restraurants.Domain.Constants;

namespace Restraurants.API.Controllers
{
    [ApiController]
    [Route("api/identity")]
    [Authorize]
    public class IdentityController(IMediator mediatr) : Controller
    {
        [HttpPatch("user/update")]
        public async Task<IActionResult> UpdateUserDetails(UpdateUserDetailsCommand updateRequest)
        {
            await mediatr.Send(updateRequest);
            return NoContent();
        }


        [HttpPost("roles/add")]
        [Authorize(Roles = UserRole.Admin)]
        public async Task<IActionResult> AssignUserRole(AssignUserRoleCommand assignRequest)
        {
            await mediatr.Send(assignRequest);
            return NoContent();
        }

        [HttpDelete("role/delete")]
        [Authorize(Roles = UserRole.Admin)]
        public async Task<IActionResult> RemoveUserRole(RemoveUserRoleCommand removeRequest)
        {
            await mediatr.Send(removeRequest);
            return NoContent();
        }
    }
}
