using Erp.Users.Application.Interfaces;
using Erp.Users.Domain.Entities;
using Erp.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Erp.Users.Infrastructure.Persistence;

public class UsersDbContext(
    DbContextOptions<UsersDbContext> options,
    IHttpContextAccessor? httpContextAccessor = null) : AuditableDbContext(options, httpContextAccessor), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<User>().Property(u => u.Id).HasMaxLength(36);
        model.Entity<User>().Property(u => u.Username).HasMaxLength(100);
        model.Entity<User>().HasIndex(u => u.Username).IsUnique();
    }
}