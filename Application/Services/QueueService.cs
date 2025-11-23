using MIA_Lab4_4.Models;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MIA_Lab4_4.Controllers;
using MIA_Lab4_4.Repositories;
using MongoDB.Bson;

namespace MIA_Lab4_4.Services;
public class QueueService : IQueueService
{
    public async Task CreateAsync(Queue user)
    {

        QueueRepository repository = new QueueRepository();
        var userRepository = new UserRepository();
        var foodRepository = new FoodRepository();
        if (userRepository.GetByIdAsync(user.UID) == null)
        {
            throw new ArgumentException("Користувача '" + user.UID + "' не існує.");
        }
        if (foodRepository.GetByIdAsync(user.FID) != null)
        {
            await repository.CreateAsync(user);
        }
        else throw new ArgumentException("Їжі '" + user.FID + "' не існує.");
    }
    public async Task<List<Queue>> GetAllAsync()
    {
        QueueRepository repository = new QueueRepository();
        return await repository.GetAllAsync();
    }
    public async Task<Queue?> GetByIdAsync(string id)
    {
        QueueRepository repository = new QueueRepository();
        return await repository.GetByIdAsync(id);
    }
    public async Task UpdateAsync(Queue user)
    {
        QueueRepository repository = new QueueRepository();
        var userRepository = new UserRepository();
        var foodRepository = new FoodRepository();
        if (userRepository.GetByIdAsync(user.UID) == null)
        {
            throw new ArgumentException("Користувача '" + user.UID + "' не існує.");
        }
        if (foodRepository.GetByIdAsync(user.FID) != null)
        {
            await repository.UpdateAsync(user);
        }
        else throw new ArgumentException("Їжі '" + user.FID + "' не існує.");
    }
    public async Task DeleteAsync(string id)
    {
        QueueRepository repository = new QueueRepository();
        if (repository.GetByIdAsync(id) != null)
        {
            await repository.DeleteAsync(id);
        }
        else throw new ArgumentException("Черги з таким ID не існує.");
 
    }
}
public interface IQueueService
{
    Task CreateAsync(Queue user);
    Task<List<Queue>> GetAllAsync();
    Task<Queue?> GetByIdAsync(string id);
    Task UpdateAsync(Queue user);
    Task DeleteAsync(string id);
}
