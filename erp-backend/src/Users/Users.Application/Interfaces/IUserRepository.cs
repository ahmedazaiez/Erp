using Erp.Users.Domain.Entities;

namespace Erp.Users.Application.Interfaces;

public interface IUserRepository
{
    Task<List<User>> ListAsync(CancellationToken ct);
    Task<User?> FindAsync(string id, CancellationToken ct);
    void Add(User user);
    void SoftDelete(User user);
}