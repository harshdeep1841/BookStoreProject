using BusinessLayer.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using RepositoryLayer.Context;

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

    // Find user using email
    public async Task<User?> GetByEmailAsync(string email)
    {
        email = email.Trim().ToLowerInvariant();

        return await _context.Users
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
}