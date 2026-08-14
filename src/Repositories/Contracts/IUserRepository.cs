using belajar_net.src.Models.Entities;

namespace belajar_net.src.Repositories.Contracts;

public interface IUserRepository
{
    Task<int> CountAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<User>> GetPagedAsync(int page, int limit, CancellationToken cancellationToken);

    Task<User?> FindByIdAsync(long id, CancellationToken cancellationToken);

    Task<bool> EmailExistsAsync(string normalizedEmail, long? excludeId, CancellationToken cancellationToken);

    Task AddAsync(User user, CancellationToken cancellationToken);

    void Remove(User user);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
