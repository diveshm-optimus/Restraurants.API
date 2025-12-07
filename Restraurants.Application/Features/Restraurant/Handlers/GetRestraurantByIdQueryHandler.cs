using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restraurants.Application.Features.Restraurants.DTOs;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Application.Restraurants.Query;
using Restraurants.Domain.Entities;
using Restraurants.Domain.Exceptions;

namespace Restraurants.Application.Restraurants.Query
{
    public class GetRestraurantByIdQueryHandler(ILogger<GetRestraurantByIdQueryHandler> logger, IMapper mapper, IRestraurantRepository restraurantRepository) : IRequestHandler<GetRestraurantByIdQuery, RestraurantDTO?>
    {
        public async Task<RestraurantDTO?> Handle(GetRestraurantByIdQuery request, CancellationToken cancellationToken)
        {
           Func<IQueryable<Restraurant>, IQueryable<Restraurant>> loadRelations = q => q
                .Include(r => r.Dishes);
            logger.LogInformation($"The restraunt with Id {request.Id} has been fetched");
            var restraurant = await restraurantRepository.GetByIdAsync(request.Id, loadRelations);

            //using the exceptions can be applied everywhere in the projecthe concrete return types and the  boolean fkgas used int he handle methods can be avoided and replcaed with these kind of exceptions.

            // nullable return types can be avoided with t
            if (restraurant == null) {
                throw new NotFoundException(nameof(Restraurant), request.Id.ToString());
            }
            var restraurantdto = mapper.Map<RestraurantDTO>(restraurant);
            //var restraurantdto=RestraurantDTO.FromEntity(restraurant);
            return restraurantdto;
        }
    }
}
