using System.Data;
using Microsoft.Data.SqlClient;
using UserCRUD.API.Data;
using UserCRUD.API.Models;

namespace UserCRUD.API.Repositories
{
    public class UserRepository
    {
        private readonly DbConnectionFactory _dbFactory;
        public UserRepository(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<IEnumerable<UserModel>> GetAllAsync()
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();
            using var cmd = new SqlCommand("dbo.sp_GetUsers", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = await cmd.ExecuteReaderAsync();
            var list = new List<UserModel>();
            while (await reader.ReadAsync())
            {

                list.Add(new UserModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                });
            }
            return list;
        }

        public async Task<UserModel?> GetByIdAsync(int id)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();
            using var cmd = new SqlCommand("dbo.sp_GetUserById", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new UserModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    // Password fields are binary; we won't send to client in DTO, but can be returned for verifying
                };
            }
            return null;
        }

        public async Task<int> CreateAsync(string name, string email, byte[] passwordHash, byte[] passwordSalt)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();
            using var cmd = new SqlCommand("dbo.sp_User_CRUD", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.VarBinary, -1) { Value = passwordHash });
            cmd.Parameters.Add(new SqlParameter("@PasswordSalt", SqlDbType.VarBinary, -1) { Value = passwordSalt });
            cmd.Parameters.AddWithValue("@action", 'I');
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<int> UpdateAsync(int id, string name, string email, byte[] passwordHash, byte[] passwordSalt)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();
            using var cmd = new SqlCommand("dbo.sp_User_CRUD", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.VarBinary, -1) { Value = passwordHash });
            cmd.Parameters.Add(new SqlParameter("@PasswordSalt", SqlDbType.VarBinary, -1) { Value = passwordSalt });
            cmd.Parameters.AddWithValue("@action", 'U');
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<int> DeleteAsync(int id)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();
            using var cmd = new SqlCommand("dbo.sp_User_CRUD", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@action", 'D');
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
    }
}
