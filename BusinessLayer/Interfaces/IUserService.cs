using Models.DTOs.User;

namespace BusinessLayer.Interfaces;

public interface IUserService
{
    Task<AuthResponse> RegisterAsync(RegisterUserRequest request);

    Task<AuthResponse> LoginAsync(LoginUserRequest request);

    Task<UserResponse?> GetProfileAsync(Guid userId);

    Task<UserResponse> UpdateProfileAsync(
        Guid userId,
        UpdateUserRequest request);

    Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request);
    
    Task ForgotPasswordAsync(ForgotPasswordRequest request);

    Task ResetPasswordAsync(ResetPasswordRequest request);
}