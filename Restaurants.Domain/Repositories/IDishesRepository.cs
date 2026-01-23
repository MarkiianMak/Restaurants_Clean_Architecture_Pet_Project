using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Domain.Repositories;

public interface IDishesRepository
{
    Task<IEnumerable<Dish>> GetAllAsync();
    Task<Dish?> GetDishByIdAsync(int id);
    Task<int> CreateDishAsync(Dish restaurant);
    Task DeleteDishAsync(Dish restaurant);
    Task UpdateDishAsync(Dish restaurant);
    Task SaveChanges();
}
