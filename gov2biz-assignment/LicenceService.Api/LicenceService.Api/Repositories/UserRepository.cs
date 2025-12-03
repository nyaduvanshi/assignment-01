using Dapper;
using LicenceService.Api.Models;
using Microsoft.Data.SqlClient;

namespace LicenceService.Api.Repositories
{
        public interface IUserRepository
        {
            Task<User> ValidateUserAsync(string username, string password);
        }

        public class UserRepository : IUserRepository
        {
            private readonly IConfiguration _config;

            public UserRepository(IConfiguration config)
            {
                _config = config;
            }

            public async Task<User> ValidateUserAsync(string username, string password)
            {
                var sql = "SELECT TOP 1 * FROM UsersGov2Biz WHERE UserName = @u AND Password = @p";
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                return await conn.QuerySingleOrDefaultAsync<User>(sql, new { u = username, p = password });
            }
        }
}
