using ECommerce.Core.Entities;

namespace ECommerce.Core.Interfaces;

public interface IUserRepository  // Asegurar que sea public
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User> AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(int id);
}