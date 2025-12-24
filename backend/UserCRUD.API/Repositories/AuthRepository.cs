using Microsoft.Data.SqlClient;
using System.Data;
using UserCRUD.API.Data;
using UserCRUD.API.Models;

namespace UserCRUD.API.Repositories
{
    public class AuthRepository
    {
        private readonly DbConnectionFactory _dbFactory;

        public AuthRepository(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // Get user by email/username with password hash and salt
        public async Task<AuthUserModel?> GetUserForAuthAsync(string username)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("sp_GetUserForAuth", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Username", username);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new AuthUserModel
                {
                    UserId = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),

                    // Password fields
                    PasswordHash = reader.IsDBNull(reader.GetOrdinal("PasswordHash")) ?
                        null : (byte[]?)reader.GetValue(reader.GetOrdinal("PasswordHash")),
                    PasswordSalt = reader.IsDBNull(reader.GetOrdinal("PasswordSalt")) ?
                        null : (byte[]?)reader.GetValue(reader.GetOrdinal("PasswordSalt")),

                    // Role from UserDetails (or default)
                    Role = reader.IsDBNull(reader.GetOrdinal("Role")) ?
                        "User" : reader.GetString(reader.GetOrdinal("Role")),

                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ?
                        null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ?
                        null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                };
            }

            return null;
        }
    }
}