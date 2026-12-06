using Rira.UserManagement.Application.Contracts.Commands;
using Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels;
using Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories;
using Dapper;
using System.Data;

namespace Rira.UserManagement.Infrastructure.Persistence.Dapper
{
    public class UserReadRepository : IUserReadRepository
    {
        private readonly IDbConnection _connection;

        public UserReadRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<List<UserReadModel>> GetUserReadAllAsync(
            FindUserBy findUserBy)
        {
            var sql = @"
            SELECT
                Id,
                FirstName,
                LastName,
                Email
            FROM Users
            WHERE
                (@Id IS NULL OR Id = @Id)
                AND (@Email IS NULL OR Email = @Email)
            ORDER BY Id DESC;
        ";

            var result = await _connection.QueryAsync<UserReadModel>(
                sql,
                new
                {
                    Id = findUserBy.Id,
                    Email = findUserBy.Email
                });

            return result.ToList();
        }
    }
}
