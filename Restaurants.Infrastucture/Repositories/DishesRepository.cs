using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastucture.Persistance;

namespace Restaurants.Infrastucture.Repositories;

internal class DishesRepository(RestaurantsDbContext dbContext) : IDishesRepository
{
    public async Task<IEnumerable<Dish>> GetAllAsync()
    {
        var dishes = await dbContext.Dishes.ToListAsync();
        return dishes;
    }

    public async Task<Dish?> GetDishByIdAsync(int id)
    {
        var dish = await dbContext.Dishes.FirstOrDefaultAsync(x => x.Id == id);
        return dish;
    }

    public async Task<int> CreateDishAsync(Dish createDish)
    {
        dbContext.Add(createDish);
        await dbContext.SaveChangesAsync();
        return createDish.Id;

    }

    public async Task DeleteDishAsync(Dish dish)
    {
        dbContext.Remove(dish);
        await dbContext.SaveChangesAsync();

    }

    public async Task UpdateDishAsync(Dish dish)
    {
        dbContext.Update(dish);
        await dbContext.SaveChangesAsync();
    }

    public async Task SaveChanges()
    {
        await dbContext.SaveChangesAsync();
    }
}
