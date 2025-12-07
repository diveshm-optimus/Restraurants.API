using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restraurants.Application.Features.Users.Commands.UpdateUserDetails;
using Restraurants.Application.Interfaces;
using Restraurants.Domain.Entities;
using Restraurants.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Restraurants.Application.Features.Users.Handlers
{
     public class AssignUserRoleCommandHandler(ILogger<AssignUserRoleCommandHandler> logger, UserManager<User> userManager, RoleManager<IdentityRole> roleManager) :IRequestHandler<AssignUserRoleCommand>
    {
        public async Task Handle(AssignUserRoleCommand request, CancellationToken cancellationToken)
        {
            var dbUser = await userManager.FindByEmailAsync(request.Email.ToString());

            if(dbUser == null)
            {
                logger.LogWarning("User with email {Email} not found", request.Email);
                throw  new NotFoundException(nameof(User), request.Email);
            }

            logger.LogInformation("Assigning role to user {UserId} {@Request}", request.Role, request );
            var role = await roleManager.FindByNameAsync(request.Role);

            if(role == null)
            {
                logger.LogWarning("Role {Role} not found", request.Role);
                throw new NotFoundException(nameof(IdentityRole), request.Role);
            }

            await userManager.AddToRoleAsync(dbUser, role.Name!);
        }
    }
}
