using Erp.Users.Application.Interfaces;
using Erp.Users.Domain.Entities;
using Erp.Users.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Erp.Users.Infrastructure.Repositories;

public sealed class UserRepository(UsersDbContext db) : IUserRepository
{
    public Task<List<User>> ListAsync(CancellationToken ct) =>
        db.Users.OrderBy(u => u.Username).ToListAsync(ct);

    public Task<User?> FindAsync(string id, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(user => user.Id == id, ct);

    public void Add(User user) => db.Users.Add(user);

    public void SoftDelete(User user) => user.IsActive = false;
}