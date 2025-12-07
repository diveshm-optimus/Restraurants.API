using MediatR;
using Microsoft.Extensions.Logging;
using Restraurants.Application.Interfaces;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Application.Restraurants.Command;
using Restraurants.Domain.Constants;
using Restraurants.Domain.Entities;
using Restraurants.Domain.Exceptions;

namespace Restraurants.Application.Restraurants.Command
{
    public class DeleteRestraurantCommandHandler(ILogger<DeleteRestraurantCommandHandler> logger, IRestraurantRepository restraurantrepository, IRestraurantAuthorizationService restraurantAuthorizationService) : IRequestHandler<DeleteRestraurantCommand, bool>
    {


        public async Task<bool> Handle(DeleteRestraurantCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation($"Deleting restraurant with Id {request.Id}");
            var restraurant= await restraurantrepository.GetByIdAsync(request.Id);

            if (restraurant == null)
            {
                throw new NotFoundException(nameof(Restraurant), request.Id.ToString());
            }

            if(!restraurantAuthorizationService.Authorize(restraurant, ResourceOperation.Delete))
            {
                throw new ForbidException();
            }

            return await restraurantrepository.DeleteAsync(restraurant);
        }

    }
}
