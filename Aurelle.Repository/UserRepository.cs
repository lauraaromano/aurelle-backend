using Aurelle.Data.Context;
using Aurelle.Model.Entities;
using Aurelle.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aurelle.Repository;

public class UserRepository : IUserRepository
{
    private readonly AurelleDbContext _context;

    public UserRepository(AurelleDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Users
            .AsNoTracking()
            .Where(user => user.IsActive)
            .OrderBy(user => user.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<User?> GetByIdAsync(
        int userId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user =>
                    user.UserId == userId &&
                    user.IsActive,
                cancellationToken
            );
    }

    public async Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    )
    {
        var normalizedEmail = email.Trim().ToLower();

        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user =>
                    user.Email.ToLower() == normalizedEmail &&
                    user.IsActive,
                cancellationToken
            );
    }

    public async Task<bool> EmailExistsAsync(
        string email,
        int? userIdToIgnore = null,
        CancellationToken cancellationToken = default
    )
    {
        var normalizedEmail = email.Trim().ToLower();

        return await _context.Users
            .AsNoTracking()
            .AnyAsync(
                user =>
                    user.Email.ToLower() == normalizedEmail &&
                    user.IsActive &&
                    (
                        userIdToIgnore == null ||
                        user.UserId != userIdToIgnore
                    ),
                cancellationToken
            );
    }

    public async Task<User> AddAsync(
        User user,
        CancellationToken cancellationToken = default
    )
    {
        await _context.Users.AddAsync(
            user,
            cancellationToken
        );

        await _context.SaveChangesAsync(cancellationToken);

        return user;
    }

    public async Task<User> UpdateAsync(
        User user,
        CancellationToken cancellationToken = default
    )
    {
        _context.Users.Update(user);

        await _context.SaveChangesAsync(cancellationToken);

        return user;
    }

    public async Task<bool> DeleteAsync(
        User user,
        CancellationToken cancellationToken = default
    )
    {
        _context.Users.Remove(user);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

}
