using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using System;
namespace Restaurants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandHandler(ILogger<CreateDishCommandHandler> logger,
                                       IDishesRepository dishesRepository,
                                       IRestaurantsRepository restaurantsRepository,
                                       IMapper mapper) : IRequestHandler<CreateDishCommand, int>
{
    public async Task<int> Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating a new dish: {DishName}", request.Name);
        var restaurant = await restaurantsRepository.GetRestaurantByIdAsync(request.RestaurantId);
        if(restaurant == null) { 
            logger.LogWarning("Restaurant with ID {RestaurantId} not found.", request.RestaurantId);
            throw new NotFoundException($"Restaurant with ID {request.RestaurantId} not found.", request.RestaurantId.ToString());
        }

        var dishDto = mapper.Map<Dish>(request);
        int newDishId = await dishesRepository.CreateDishAsync(dishDto);
        logger.LogInformation("Dish created successfully with ID: {DishId}", newDishId);
        return newDishId;

    }
}
