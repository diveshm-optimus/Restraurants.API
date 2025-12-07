using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restraurants.Application.Features.Users.Commands.UpdateUserDetails;
using Restraurants.Application.Interfaces;
using Restraurants.Domain.Entities;
using Restraurants.Domain.Exceptions;

namespace Restraurants.Application.Features.Users.Handlers
{
    public class UpdateUserDetailsCommandHandler(IUserStore<User> userStore, ILogger<UpdateUserDetailsCommandHandler> logger, IUserContext userContext) : IRequestHandler<UpdateUserDetailsCommand>
    {
        public async Task Handle(UpdateUserDetailsCommand request, CancellationToken cancellationToken)
        {
            var user = userContext.GetCurrentUser();
            logger.LogInformation("Updating user details for user {UserId}", user!.Id);

            var dbUser = await userStore.FindByIdAsync(user!.Id, cancellationToken);

            if (dbUser == null) {
                throw new NotFoundException(nameof(User), user!.Id.ToString());
            }
            dbUser.Nationality = request.Nationality;
            dbUser.DateOfBirth = request.DateOfBirth;

            await userStore.UpdateAsync(dbUser, cancellationToken);
        }
    }
}
