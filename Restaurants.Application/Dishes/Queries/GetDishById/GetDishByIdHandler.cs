

using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Dishes.Queries.GetDishById;

public class GetDishByIdHandler(ILogger<GetDishByIdHandler> logger,
                                 IDishesRepository dishesRepository,
                                 IRestaurantsRepository restaurantsRepository,
                                 IMapper mapper) : IRequestHandler<GetDishByIdQuery, DishDto>
{
    public async Task<DishDto> Handle(GetDishByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting dish {DishId} from restaurant  {RestaurantId}", request.DishId, request.RestaurantId);
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if (restaurant == null)
        {
            throw new NotFoundException(nameof(Restaurant), request.RestaurantId.ToString());
        }
        var dish = restaurant.Dishes.FirstOrDefault(d => d.Id == request.DishId);
        if(dish == null)
        {
            throw new NotFoundException(nameof(Dish), request.DishId.ToString());
        }
        var dishDto = mapper.Map<DishDto>(dish);
        return dishDto;
    }
}
