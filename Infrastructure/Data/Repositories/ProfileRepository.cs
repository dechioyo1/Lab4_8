using MIA_Lab4_4.Driving;
using MongoDB.Driver;
using MIA_Lab4_4.Models;

namespace MIA_Lab4_4.Repositories;

public interface IProfileRepository
{
    Task CreateAsync(Profile user);
    Task<List<Profile>> GetAsync();
    Task<Profile?> GetByUsernameAsync(string username);
    Task<Profile> GetAsync(string id);
    Task UpdateAsync(Profile user);
    Task DeleteAsync(string id);
}


public class ProfileRepo : IProfileRepository
{
    private IMongoCollection<Profile> _collection;

    public ProfileRepo()
    {
        _collection = MongoDBClient.Instance.GetCollection<Profile>("Profiles");
    }

    // Read
    public async Task<Profile> GetAsync(string id) => await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
    public async Task<Profile?> GetByUsernameAsync(string username)
        => await _collection.Find(u => u.Username == username).FirstOrDefaultAsync();
    public async Task<List<Profile>> GetAsync() => await _collection.Find(x => true).ToListAsync();

    // Create, Update, Delete
    public async Task CreateAsync(Profile user) => await _collection.InsertOneAsync(user);
    public async Task DeleteAsync(string id) => await _collection.DeleteOneAsync(x => x.Id == id);
    public async Task UpdateAsync(Profile user) => await _collection.ReplaceOneAsync(x => x.Id == user.Id, user);
}