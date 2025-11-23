using MIA_Lab4_4.Models;
using MIA_Lab4_4.Repositories;

namespace MIA_Lab4_4.Services;

public interface IProfileService
{
    Task CreateAsync(Profile todoItem);
    Task<List<Profile>> GetAsync();
    Task<Profile?> GetByUsernameAsync(string username);
    Task<Profile> GetAsync(string id);
    Task UpdateAsync(Profile todoItem);
    Task DeleteAsync(string id);
}

public class ProfileService : IProfileService
{
    private readonly IProfileRepository _userRepository;

    public ProfileService(IProfileRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task CreateAsync(Profile user) => await _userRepository.CreateAsync(user);
    public async Task DeleteAsync(string id) => await _userRepository.DeleteAsync(id);
    public async Task<List<Profile>> GetAsync() => await _userRepository.GetAsync();
    public async Task<Profile?> GetByUsernameAsync(string username) => await _userRepository.GetByUsernameAsync(username);
    public async Task<Profile> GetAsync(string id) => await _userRepository.GetAsync(id);
    public async Task UpdateAsync(Profile user) => await _userRepository.UpdateAsync(user);
}
