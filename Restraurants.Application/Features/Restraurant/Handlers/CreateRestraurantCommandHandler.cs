using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restraurants.Application.Features.Restraurants.Command;
using Restraurants.Application.Interfaces;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Domain.Entities;

namespace Restraurants.Application.Features.Restraurants.Handlers
{
    public class CreateRestraurantCommandHandler(ILogger<CreateRestraurantCommandHandler> logger, IRestraurantRepository restraurantRepository, IMapper mapper, IUserContext userConetxt) : IRequestHandler<CreateRestraurantCommand, bool>
    {
        public async Task<bool> Handle(CreateRestraurantCommand request, CancellationToken cancellationToken)
        {
            var currentUser = userConetxt.GetCurrentUser();
            logger.LogInformation($"Creating a restraurant for {currentUser?.Email}");
            
            var restraurant = mapper.Map<Restraurant>(request);
            restraurant.OwnerId = currentUser!.Id;
            //Console.WriteLine(restraurant.Category);
            var isCreated = await restraurantRepository.CreateAsync(restraurant);
            return isCreated;
        }
    }
}
