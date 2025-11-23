using MIA_Lab4_4.Driving;
using MongoDB.Driver;
using MIA_Lab4_4.Models;

namespace MIA_Lab4_4.Repositories;
public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _usercollection;

    public UserRepository()
    {
        _usercollection = MongoDBClient.Instance.GetCollection<User>("Users");
    }

    public async Task CreateAsync(User user) =>
        await _usercollection.InsertOneAsync(user);

    public async Task<List<User>> GetAllAsync() =>
        await _usercollection.Find(_ => true).ToListAsync();

    public async Task<User?> GetByIdAsync(string id) =>
        await _usercollection.Find(u => u.ID == id).FirstOrDefaultAsync();

    public async Task UpdateAsync(User user) =>
        await _usercollection.ReplaceOneAsync(u => u.ID == user.ID, user);

    public async Task DeleteAsync(string id) =>
        await _usercollection.DeleteOneAsync(u => u.ID == id);
}

public interface IUserRepository
{
    Task CreateAsync(User user);
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(string id);
    Task UpdateAsync(User user);
    Task DeleteAsync(string id);
}

