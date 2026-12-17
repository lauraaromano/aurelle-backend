using Aurelle.Model.Entities;

namespace Aurelle.Repository.Interfaces;

public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<User?> GetByIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    );

    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    );

    Task<bool> EmailExistsAsync(
        string email,
        int? userIdToIgnore = null,
        CancellationToken cancellationToken = default
    );

    Task<User> AddAsync(
        User user,
        CancellationToken cancellationToken = default
    );

    Task<User> UpdateAsync(
        User user,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeleteAsync(
        User user,
        CancellationToken cancellationToken = default
    );
}
