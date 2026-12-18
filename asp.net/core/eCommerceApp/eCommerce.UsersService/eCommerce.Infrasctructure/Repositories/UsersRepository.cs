using Dapper;
using eCommerce.Application.RepositoryContracts;
using eCommerce.Domain.Entities;
using eCommerce.Infrastructure.Data;

namespace eCommerce.Infrastructure.Repositories;

internal class UsersRepository(PostgresConnection db) : IUsersRepository
{
    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        user.UserId = Guid.NewGuid();
        
        string query = @"INSERT INTO public.""Users""
            (""UserId"", ""ExternalUserId"", ""Email"", ""UserName"", ""Gender"")
            VALUES (@UserId, @ExternalUserId, @Email, @UserName, @Gender)";

        int rowsAffected = await db.DbConnection.ExecuteAsync(query, user);
        if (rowsAffected > 0)
        {
            return user;
        }
        return null;
    }

    public async Task<ApplicationUser?> GetUserByEmail(string? email)
    {
        string query = @"SELECT * FROM public.""Users"" WHERE @Email=""Email""";

        var param = new { Email = email };
        var user = await db.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, param);
        return user;
    }

    public async Task<ApplicationUser?> GetUserByExternalUserId(string externalUserId)
    {
        string query = @"SELECT *
            FROM public.""Users""
            WHERE ""ExternalUserId"" = @ExternalUserId";

        var param = new { ExternalUserId = externalUserId };
        return await db.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, param);
    }

    public async Task<ApplicationUser?> GetUserByUserId(Guid? userId)
    {
        string query = @"SELECT * FROM public.""Users"" WHERE ""UserId""=@UserId";
        var param = new { UserId = userId };

        using var connection = db.DbConnection;
        return await connection.QueryFirstOrDefaultAsync<ApplicationUser>(query, param);

    }
}
