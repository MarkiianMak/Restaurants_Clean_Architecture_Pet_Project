using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurants;

public class UpdateRestaurantCommandHandler(ILogger<UpdateRestaurantCommand> logger,
                                            IRestaurantsRepository restaurantsRepository,
                                            IMapper mapper) : IRequestHandler<UpdateRestaurantCommand>
{
    public async Task Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating Restaurant {RestaurantId}",request.Id);
        var exist = await restaurantsRepository.GetRestaurantByIdAsync(request.Id);
        if (exist == null)
            throw new NotFoundException(nameof(Restaurant), request.Id.ToString());
        mapper.Map(request, exist);
        await restaurantsRepository.SaveChanges();
    

    }
}
