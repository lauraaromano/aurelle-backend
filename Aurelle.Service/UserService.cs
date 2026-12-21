using Aurelle.Model.DTOs.Users;
using Aurelle.Model.Entities;
using Aurelle.Repository.Interfaces;
using Aurelle.Service.Interfaces;
using Aurelle.Service.Security;

namespace Aurelle.Service;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public UserService(
        IUserRepository userRepository,
        ITokenService tokenService
    )
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        var users = await _userRepository.GetAllAsync(
            cancellationToken
        );

        return users
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<UserResponse?> GetByIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        if (userId <= 0)
        {
            return null;
        }

        var user = await _userRepository.GetByIdAsync(
            userId,
            cancellationToken
        );

        return user is null
            ? null
            : MapToResponse(user);
    }

    public async Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var normalizedEmail = NormalizeEmail(request.Email);

        var emailExists = await _userRepository.EmailExistsAsync(
            normalizedEmail,
            cancellationToken: cancellationToken
        );

        if (emailExists)
        {
            throw new InvalidOperationException(
                "Já existe um usuário cadastrado com este e-mail."
            );
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password
            ),
            Role = "Client",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };

        var createdUser = await _userRepository.AddAsync(
            user,
            cancellationToken
        );

        return MapToResponse(createdUser);
    }

    public async Task<UserResponse?> UpdateAsync(
        int userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (userId <= 0)
        {
            return null;
        }

        var user = await _userRepository.GetByIdAsync(
            userId,
            cancellationToken
        );

        if (user is null)
        {
            return null;
        }

        var normalizedEmail = NormalizeEmail(request.Email);

        var emailExists = await _userRepository.EmailExistsAsync(
            normalizedEmail,
            userId,
            cancellationToken
        );

        if (emailExists)
        {
            throw new InvalidOperationException(
                "Já existe outro usuário cadastrado com este e-mail."
            );
        }

        var wantsToChangePassword =
            !string.IsNullOrWhiteSpace(request.Password);

        if (wantsToChangePassword)
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            {
                throw new InvalidOperationException(
                    "Informe a senha atual para alterar a senha."
                );
            }

            var currentPasswordIsValid =
                BCrypt.Net.BCrypt.Verify(
                    request.CurrentPassword,
                    user.PasswordHash
                );

            if (!currentPasswordIsValid)
            {
                throw new InvalidOperationException(
                    "A senha atual está incorreta."
                );
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password
            );
        }

        user.FullName = request.FullName.Trim();
        user.Email = normalizedEmail;
        user.UpdatedAt = DateTime.UtcNow;

        var updatedUser = await _userRepository.UpdateAsync(
            user,
            cancellationToken
        );

        return MapToResponse(updatedUser);
    }

    public async Task<bool> DeleteAsync(
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        if (userId <= 0)
        {
            return false;
        }

        var user = await _userRepository.GetByIdAsync(
            userId,
            cancellationToken
        );

        if (user is null)
        {
            return false;
        }

        return await _userRepository.DeleteAsync(
            user,
            cancellationToken
        );
    }

    public async Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var normalizedEmail = NormalizeEmail(request.Email);

        var user = await _userRepository.GetByEmailAsync(
            normalizedEmail,
            cancellationToken
        );

        if (user is null || !user.IsActive)
        {
            return null;
        }

        var passwordIsValid = BCrypt.Net.BCrypt.Verify(
            request.Password,
            user.PasswordHash
        );

        if (!passwordIsValid)
        {
            return null;
        }

        var token = _tokenService.GenerateToken(user);

        return new LoginResponse
        {
            Token = token,
            User = MapToResponse(user),
        };
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
        };
    }
}