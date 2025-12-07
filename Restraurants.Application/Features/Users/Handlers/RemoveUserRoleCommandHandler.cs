using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restraurants.Application.Features.Users.Commands.UpdateUserDetails;
using Restraurants.Domain.Entities;
using Restraurants.Domain.Exceptions;

namespace Restraurants.Application.Features.Users.Handlers
{
    public class RemoveUserRoleCommandHandler(ILogger<RemoveUserRoleCommandHandler> logger, UserManager<User> userManager, RoleManager<IdentityRole> roleManager) : IRequestHandler<RemoveUserRoleCommand>
    {

        public async Task Handle(RemoveUserRoleCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Removing role {@Request}", request);

            var dbUser = await userManager.FindByEmailAsync(request.Email.ToString());
            if (dbUser == null)
            {
                logger.LogWarning("User with email {Email} not found", request.Email);
                throw new NotFoundException(nameof(User), request.Email);
            }
            var role = await roleManager.FindByNameAsync(request.Role);

            if (role == null)
            {
                logger.LogWarning("Role {Role} not found", request.Role);
                throw new NotFoundException(nameof(IdentityRole), request.Role);
            }
            await userManager.RemoveFromRoleAsync(dbUser, role.Name!);
        }
    }
}
