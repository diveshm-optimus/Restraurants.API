using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restraurants.Application.Interfaces;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Domain.Constants;
using Restraurants.Domain.Entities;
using Restraurants.Domain.Exceptions;

namespace Restraurants.Application.Restraurants.Command
{
    public class UpdateRestraurantCommandHandler(ILogger<UpdateRestraurantCommandHandler> logger, IRestraurantRepository restraurantrepository, IRestraurantAuthorizationService restraurantAuthorizationService, IMapper mapper) : IRequestHandler<UpdateRestraurantCommand, bool>
    {


        public async Task<bool> Handle(UpdateRestraurantCommand command, CancellationToken cancellationToken)
        {
            logger.LogInformation($"Updating the restraurant with Id {command.Id}");

            var restraurants = await restraurantrepository.GetByIdAsync(command.Id);


            if (restraurants == null)
            {
                throw new NotFoundException(nameof(Restraurant), command.Id.ToString());
            }

            if (!restraurantAuthorizationService.Authorize(restraurants, ResourceOperation.Update))
            {
                throw new ForbidException();
            }

            //Source->destination
            mapper.Map(command, restraurants);
            return await  restraurantrepository.UpdateAsync(restraurants);
        }
    }
}