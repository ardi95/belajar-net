using belajar_net.src.Models.Entities;
using belajar_net.src.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace belajar_net.src.Repositories;

public sealed class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return dbContext.Users.CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetPagedAsync(int page, int limit, CancellationToken cancellationToken)
    {
        var skip = (page - 1) * limit;

        return await dbContext.Users
            .AsNoTracking()
            .OrderByDescending(user => user.Id)
            .Skip(skip)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public Task<User?> FindByIdAsync(long id, CancellationToken cancellationToken)
    {
        return dbContext.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    public Task<bool> EmailExistsAsync(string normalizedEmail, long? excludeId, CancellationToken cancellationToken)
    {
        return dbContext.Users.AnyAsync(
            user => user.Email == normalizedEmail && (!excludeId.HasValue || user.Id != excludeId.Value),
            cancellationToken);
    }

    public Task AddAsync(User user, CancellationToken cancellationToken)
    {
        return dbContext.Users.AddAsync(user, cancellationToken).AsTask();
    }

    public void Remove(User user)
    {
        dbContext.Users.Remove(user);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
