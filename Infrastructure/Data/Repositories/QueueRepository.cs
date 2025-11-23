using MIA_Lab4_4.Driving;
using MongoDB.Driver;
using MIA_Lab4_4.Models;

namespace MIA_Lab4_4.Repositories;
public class QueueRepository : IQueueRepository
{
    private readonly IMongoCollection<Queue> _queuecollection;

    public QueueRepository()
    {
        _queuecollection = MongoDBClient.Instance.GetCollection<Queue>("Queues");
    }

    public async Task CreateAsync(Queue user) =>
        await _queuecollection.InsertOneAsync(user);

    public async Task<List<Queue>> GetAllAsync() =>
        await _queuecollection.Find(_ => true).ToListAsync();

    public async Task<Queue?> GetByIdAsync(string id) =>
        await _queuecollection.Find(u => u.ID == id).FirstOrDefaultAsync();

    public async Task UpdateAsync(Queue user) =>
        await _queuecollection.ReplaceOneAsync(u => u.ID == user.ID, user);

    public async Task DeleteAsync(string id) =>
        await _queuecollection.DeleteOneAsync(u => u.ID == id);
}

public interface IQueueRepository
{
    Task CreateAsync(Queue user);
    Task<List<Queue>> GetAllAsync();
    Task<Queue?> GetByIdAsync(string id);
    Task UpdateAsync(Queue user);
    Task DeleteAsync(string id);
}

