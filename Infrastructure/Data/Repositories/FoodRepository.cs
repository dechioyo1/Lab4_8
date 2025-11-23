using MIA_Lab4_4.Driving;
using MongoDB.Driver;
using MIA_Lab4_4.Models;

namespace MIA_Lab4_4.Repositories;
public class FoodRepository : IFoodRepository
{
    private readonly IMongoCollection<Food> _foodcollection;

    public FoodRepository()
    {
        _foodcollection = MongoDBClient.Instance.GetCollection<Food>("Foods");
    }

    public async Task CreateAsync(Food user) =>
        await _foodcollection.InsertOneAsync(user);

    public async Task<List<Food>> GetAllAsync() =>
        await _foodcollection.Find(_ => true).ToListAsync();

    public async Task<Food?> GetByIdAsync(string id) =>
        await _foodcollection.Find(u => u.ID == id).FirstOrDefaultAsync();

    public async Task UpdateAsync(Food user) =>
        await _foodcollection.ReplaceOneAsync(u => u.ID == user.ID, user);

    public async Task DeleteAsync(string id) =>
        await _foodcollection.DeleteOneAsync(u => u.ID == id);
}

public interface IFoodRepository
{
    Task CreateAsync(Food user);
    Task<List<Food>> GetAllAsync();
    Task<Food?> GetByIdAsync(string id);
    Task UpdateAsync(Food user);
    Task DeleteAsync(string id);
}

