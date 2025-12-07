using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Restraurants.Application.Features.Restraurants.DTOs;
using Restraurants.Application.Interfaces.Repositories;
using Restraurants.Domain.Entities;

namespace Restraurants.Application.Features.Restraurants.Query
{
    public class GetAllRestraurantQueryHandler(ILogger<GetAllRestraurantQueryHandler> logger, IMapper mapper, IRestraurantRepository restraurantRepository) : IRequestHandler<GetAllRestraurantQuery, IEnumerable<RestraurantDTO>>
    {
        public async Task<IEnumerable<RestraurantDTO>> Handle(GetAllRestraurantQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("getting all the restraurants");
            Func<IQueryable<Restraurant>, IQueryable<Restraurant>> loadRelations = q => q
                .Include(r => r.Dishes);
            var restraurants = await restraurantRepository.GetAllAsync(loadRelations);
                
            var restraurantdtos = mapper.Map<IEnumerable<RestraurantDTO>>(restraurants);
            //var restraurantdto = restraurants.Select(RestraurantDTO.FromEntity).ToList();
            if (restraurantdtos == null || !restraurantdtos.Any())
            {
                return Enumerable.Empty<RestraurantDTO>();
            }
            return restraurantdtos;
        }
    }
}
