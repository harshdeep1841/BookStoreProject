using System.Security.Cryptography;
using System.Text;
using BusinessLayer.Interfaces;
using RepositoryLayer.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using Models.Constants;
using Models.DTOs.User;
using Models.Entities;
using RepositoryLayer.Interfaces;

namespace BusinessLayer.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;

    public UserService(
        IUserRepository userRepository,
        IJwtService jwtService,
        IEmailSender emailSender,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _emailSender = emailSender;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(
        RegisterUserRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var existingUser = await _userRepository.GetByEmailAsync(email);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "User with this email already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = email,
            MobileNumber = request.MobileNumber.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password),
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleIds.User
        };

        await _userRepository.AddAsync(user);

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(
        LoginUserRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(email);

        if (user == null ||
            !BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash))
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        return CreateAuthResponse(user);
    }

    public async Task<UserResponse?> GetProfileAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        return user == null ? null : MapToResponse(user);
    }

    public async Task<UserResponse> UpdateProfileAsync(
        Guid userId,
        UpdateUserRequest request)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        user.FullName = request.FullName.Trim();
        user.MobileNumber = request.MobileNumber.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user);

        return MapToResponse(user);
    }

    public async Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        if (!BCrypt.Net.BCrypt.Verify(
                request.CurrentPassword,
                user.PasswordHash))
        {
            throw new UnauthorizedAccessException(
                "Current password is incorrect.");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(
            request.NewPassword);

        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user);
    }

    private AuthResponse CreateAuthResponse(User user)
    {
        return new AuthResponse
        {
            Token = _jwtService.GenerateToken(
                user.Id,
                user.FullName,
                user.Email, user.Role.Name),

            User = MapToResponse(user)
        };
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            MobileNumber = user.MobileNumber,
            CreatedAt = user.CreatedAt
        };
    }
    
    

public async Task ForgotPasswordAsync(ForgotPasswordRequest request)
{
    var user = await _userRepository.GetByEmailAsync(request.Email);

    // Do not reveal whether an email address exists.
    if (user == null)
        return;

    // Invalidate earlier outstanding reset tokens.
    await _userRepository.InvalidatePasswordResetTokensAsync(user.Id);

    // Generate a cryptographically secure random token.
    var randomBytes = RandomNumberGenerator.GetBytes(32);

    var rawToken = Convert.ToBase64String(randomBytes)
        .Replace("+", "-")
        .Replace("/", "_")
        .Replace("=", "");

    // Store only the SHA-256 hash in the database.
    var tokenHash = Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));

    var resetToken = new PasswordResetToken
    {
        UserId = user.Id,
        TokenHash = tokenHash,
        CreatedAt = DateTime.UtcNow,
        ExpiresAt = DateTime.UtcNow.AddMinutes(15)
    };

    await _userRepository.AddPasswordResetTokenAsync(resetToken);

    // Send the raw token through email.
    // Copy this token from your email into Swagger.
    await _emailSender.SendPasswordResetEmailAsync(
        user.Email,
        rawToken
    );
}

public async Task ResetPasswordAsync(ResetPasswordRequest request)
{
    // Hash the supplied token to find its database record.
    var tokenHash = Convert.ToHexString(
        SHA256.HashData(
            Encoding.UTF8.GetBytes(request.Token)));

    var resetToken =
        await _userRepository.GetPasswordResetTokenAsync(tokenHash);

    // Validate token existence, usage and expiry.
    if (resetToken == null ||
        resetToken.UsedAt != null ||
        resetToken.ExpiresAt <= DateTime.UtcNow)
    {
        throw new InvalidOperationException(
            "The reset token is invalid or has expired.");
    }

    var user = await _userRepository.GetByIdAsync(resetToken.UserId);

    if (user == null)
    {
        throw new InvalidOperationException(
            "The reset token is invalid or has expired.");
    }

    // Hash the new password using the same scheme as registration.
    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(
        request.NewPassword);

    user.UpdatedAt = DateTime.UtcNow;

    await _userRepository.UpdateAsync(user);

    // Make this token single-use.
    resetToken.UsedAt = DateTime.UtcNow;

    await _userRepository.UpdatePasswordResetTokenAsync(resetToken);

    // Invalidate any other outstanding reset tokens.
    await _userRepository.InvalidatePasswordResetTokensAsync(user.Id);
}


}