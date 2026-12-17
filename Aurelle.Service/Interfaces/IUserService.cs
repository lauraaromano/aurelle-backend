using Aurelle.Model.DTOs.Users;

namespace Aurelle.Service.Interfaces;

public interface IUserService
{
    Task<IReadOnlyList<UserResponse>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<UserResponse?> GetByIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    );

    Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default
    );

    Task<UserResponse?> UpdateAsync(
        int userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeleteAsync(
        int userId,
        CancellationToken cancellationToken = default
    );

    Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default
    );
}
