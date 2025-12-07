
//using AutoMapper;
//using Microsoft.Extensions.Logging;
//using Restraurants.Application.Features.Restraurants.Command;
//using Restraurants.Application.Features.Restraurants.DTOs;
//using Restraurants.Application.Interfaces.Repositories;
//using Restraurants.Domain.Entities;

//namespace Restraurants.Application.Features.Restraurants
//{
//    internal class RestraurantService(IRestraurantRepository restraurantRepository, ILogger<RestraurantService> logger, IMapper mapper) : IRestraurantService
//    {
//        //public async Task<IEnumerable<RestraurantDTO?>> GetAllAsync()
//        //{
//        //    logger.LogInformation("Getting all the restraurants");
//        //    var restraurants = await restraurantRepository.GetAllAsync();

//        //    // destination <- source 
//        //    var restraurantdtos = mapper.Map<IEnumerable<RestraurantDTO>>(restraurants);
//        //    //var restraurantdto = restraurants.Select(RestraurantDTO.FromEntity).ToList();
//        //    return restraurantdtos;
//        //}

//        //public async Task<RestraurantDTO?> GetByIdAsync(int id)
//        //{
//        //    logger.LogInformation($"The restraunt with Id {id} has been fetched");
//        //    var restraurant = await restraurantRepository.GetByIdAsync(id);
//        //    var restraurantdto = mapper.Map<RestraurantDTO>(restraurant);
//        //    //var restraurantdto = RestraurantDTO.FromEntity(restraurant);
//        //    return restraurantdto == null? new RestraurantDTO(): restraurantdto;
//        //}

//        //public async Task<int> CreateAsync(CreateRestraurantCommand dto)
//        //{
//        //    logger.LogInformation("Creating a restraurant");

//        //    var restraurant = mapper.Map<Restraurant>(dto);
//        //    int id = await restraurantRepository.CreateAsync(restraurant);
//        //    return id;
//        //}
//    }
//}
