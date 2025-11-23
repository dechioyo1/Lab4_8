using MIA_Lab4_4.Models;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MIA_Lab4_4.Controllers;
using MIA_Lab4_4.Repositories;
using MongoDB.Bson;

namespace MIA_Lab4_4.Services;
public class UserService : IUserService
{
    public async Task CreateAsync(User user)
    {
        if (user.Name.Length < 2) throw new ArgumentException("Ім'я має містити від 2 літер.");
        if (Regex.IsMatch(user.Group, "^([A-Za-zА-Яа-яІіЇїЄє]{2,3})+(-)+(\\d{3})")){
            UserRepository repository = new UserRepository();
            await repository.CreateAsync(user);
        }
        else throw new ArgumentException("Назва групи не відповідає шаблону (напр. ПІ-231, КіБ-242).");
    }
    public async Task<List<User>> GetAllAsync()
    {
        UserRepository repository = new UserRepository();
        return await repository.GetAllAsync();
    }
    public async Task<User?> GetByIdAsync(string id)
    {
        UserRepository repository = new UserRepository();
        return await repository.GetByIdAsync(id);
    }
    public async Task UpdateAsync(User user)
    {
        if (user.Name.Length < 2) throw new ArgumentException("Ім'я має містити від 2 літер.");
        if (Regex.IsMatch(user.Group, "^([A-Za-zА-Яа-яІіЇїЄє]{2,3})+(-)+(\\d{3})"))
        {
            UserRepository repository = new UserRepository();
            if (repository.GetByIdAsync(user.ID) != null)
            {
                await repository.UpdateAsync(user);

            }
            else throw new ArgumentException("Користувача з таким ID не існує.");
        }
        else throw new ArgumentException("Назва групи не відповідає шаблону (напр. ПІ-231, КіБ-242).");

    }
    public async Task DeleteAsync(string id)
    {
        UserRepository repository = new UserRepository();
        if (repository.GetByIdAsync(id) != null)
        {
            await repository.DeleteAsync(id);
        }
        else throw new ArgumentException("Користувача з таким ID не існує.");
 
    }
}
public interface IUserService
{
    Task CreateAsync(User user);
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(string id);
    Task UpdateAsync(User user);
    Task DeleteAsync(string id);
}
