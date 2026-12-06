using Models.Entities;

namespace RepositoryLayer.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);

    Task<User?> GetByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email);

    Task<User> AddAsync(User user);

    Task UpdateAsync(User user);

    Task DeleteAsync(User user);
    
    
    Task AddPasswordResetTokenAsync(PasswordResetToken token);

    Task<PasswordResetToken?> GetPasswordResetTokenAsync(
        string tokenHash);

    Task InvalidatePasswordResetTokensAsync(Guid userId);

    Task UpdatePasswordResetTokenAsync(PasswordResetToken token);
}