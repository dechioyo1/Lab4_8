using MIA_Lab4_4.Models;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MIA_Lab4_4.Controllers;
using MIA_Lab4_4.Repositories;
using MongoDB.Bson;

namespace MIA_Lab4_4.Services;
public class FoodService : IFoodService
{
    public async Task CreateAsync(Food user)
    {
        FoodRepository repository = new FoodRepository();
        await repository.CreateAsync(user);
    }
    public async Task<List<Food>> GetAllAsync()
    {
        FoodRepository repository = new FoodRepository();
        return await repository.GetAllAsync();
    }
    public async Task<Food?> GetByIdAsync(string id)
    {
        FoodRepository repository = new FoodRepository();
        return await repository.GetByIdAsync(id);
    }
    public async Task UpdateAsync(Food user)
    {
        if (user.Name.Length < 2) throw new ArgumentException("Ім'я має містити від 2 літер.");
        
            var repository = new FoodRepository();
            if (repository.GetByIdAsync(user.ID) != null)
            {
                await repository.UpdateAsync(user);
            }
            else throw new ArgumentException("Їжі з таким ID не існує.");
    }
        

    
    public async Task DeleteAsync(string id)
    {
        var repository = new FoodRepository();
        if (repository.GetByIdAsync(id) != null)
        {
            await repository.DeleteAsync(id);
        }
        else throw new ArgumentException("Їжі з таким ID не існує.");
 
    }
}
public interface IFoodService
{
    Task CreateAsync(Food user);
    Task<List<Food>> GetAllAsync();
    Task<Food?> GetByIdAsync(string id);
    Task UpdateAsync(Food user);
    Task DeleteAsync(string id);
}
