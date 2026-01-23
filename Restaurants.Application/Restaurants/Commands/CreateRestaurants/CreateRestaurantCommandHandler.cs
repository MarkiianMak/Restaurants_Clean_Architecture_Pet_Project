using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurants;

public class CreateRestaurantCommandHandler(ILogger<CreateRestaurantCommand> logger,
                                            IMapper mapper,
                                            IRestaurantsRepository restaurantsRepository) : IRequestHandler<CreateRestaurantCommand, int>
{
    public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating {@Restaurant}", request);
        var restaurantDto = mapper.Map<Restaurant>(request);
        int id = await restaurantsRepository.CreateRestaurantAsync(restaurantDto);
        return id;
    }
}
