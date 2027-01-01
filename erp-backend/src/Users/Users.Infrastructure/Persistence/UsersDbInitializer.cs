using Erp.Users.Application.Interfaces;
using Erp.Users.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Erp.Users.Infrastructure.Persistence;

public static class UsersDbInitializer
{
    /// <summary>Creates the users database when missing (init.sql only runs on a fresh
    /// Postgres volume), applies migrations, then mirrors existing Keycloak users into it.</summary>
    public static async Task InitializeAsync(
        UsersDbContext db, IKeycloakAdminClient keycloak, IConfiguration config, CancellationToken ct)
    {
        var builder = new NpgsqlConnectionStringBuilder(config.GetConnectionString("Db"));
        var database = builder.Database;
        builder.Database = "postgres";

        await using (var connection = new NpgsqlConnection(builder.ConnectionString))
        {
            await connection.OpenAsync(ct);
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT 1 FROM pg_database WHERE datname = @name";
            command.Parameters.AddWithValue("name", database!);
            if (await command.ExecuteScalarAsync(ct) is null)
            {
                command.Parameters.Clear();
                command.CommandText = $"CREATE DATABASE \"{database}\"";
                await command.ExecuteNonQueryAsync(ct);
            }
        }

        await db.Database.MigrateAsync(ct);

        var remote = await keycloak.ListUsersAsync(ct);
        foreach (var user in remote.Where(u => !u.Username.StartsWith("service-account-")))
        {
            var role = await keycloak.GetUserRoleAsync(user.Id, ct);
            var local = await db.Users.IgnoreQueryFilters()
                .FirstOrDefaultAsync(local => local.Id == user.Id, ct);

            if (local is null)
            {
                local = await db.Users.IgnoreQueryFilters()
                    .FirstOrDefaultAsync(local => local.Username == user.Username, ct);

                if (local is not null)
                {
                    var previousId = local.Id;
                    db.Entry(local).State = EntityState.Detached;
                    var updatedRows = await db.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE \"Users\" SET \"Id\" = {user.Id} WHERE \"Id\" = {previousId}", ct);
                    if (updatedRows != 1)
                        throw new InvalidOperationException($"Could not synchronize user '{user.Username}'.");

                    local = await db.Users.IgnoreQueryFilters()
                        .SingleAsync(local => local.Id == user.Id, ct);
                }
            }

            if (local is not null)
            {
                (local.Username, local.Email, local.FirstName, local.LastName, local.Enabled, local.Role) =
                    (user.Username, user.Email, user.FirstName, user.LastName, user.Enabled, role);
            }
            else
            {
                db.Users.Add(new User
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Enabled = user.Enabled,
                    Role = role
                });
            }
        }
        await db.SaveChangesAsync(ct);
    }
}