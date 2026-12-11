using Microsoft.EntityFrameworkCore;
using Models.Entities;
using RepositoryLayer.Context;
using RepositoryLayer.Interfaces.Repositories;
namespace RepositoryLayer.Repositories;

public class UserRepository : IUserRepository
{
    private readonly BookStoreDbContext _context;

    public UserRepository(BookStoreDbContext context)
    {
        _context = context;
    }

    // Get user using primary key
    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users
            .FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        email = email.Trim().ToLowerInvariant();

        return await _context.Users
            .Include(user => user.Role)
            .FirstOrDefaultAsync(user => user.Email == email);
    }

    // Check whether email already exists
    public async Task<bool> EmailExistsAsync(string email)
    {
        email = email.Trim().ToLowerInvariant();

        return await _context.Users
            .AnyAsync(user => user.Email == email);
    }

    // Add new user
    public async Task<User> AddAsync(User user)
    {
        await _context.Users.AddAsync(user);

        await _context.SaveChangesAsync();

        return user;
    }

    // Update existing user
    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);

        await _context.SaveChangesAsync();
    }

    // Delete user
    public async Task DeleteAsync(User user)
    {
        _context.Users.Remove(user);

        await _context.SaveChangesAsync();
    }
    
    
    public async Task AddPasswordResetTokenAsync(
        PasswordResetToken token)
    {
        await _context.PasswordResetTokens.AddAsync(token);
        await _context.SaveChangesAsync();
    }

    public async Task<PasswordResetToken?> GetPasswordResetTokenAsync(
        string tokenHash)
    {
        return await _context.PasswordResetTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash);
    }

    public async Task InvalidatePasswordResetTokensAsync(Guid userId)
    {
        var tokens = await _context.PasswordResetTokens
            .Where(x => x.UserId == userId && x.UsedAt == null)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.UsedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task UpdatePasswordResetTokenAsync(
        PasswordResetToken token)
    {
        _context.PasswordResetTokens.Update(token);
        await _context.SaveChangesAsync();
    }
}