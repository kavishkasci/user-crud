using System.Data;
using Microsoft.Data.SqlClient;
using UserCRUD.API.Data;
using UserCRUD.API.Models;

namespace UserCRUD.API.Repositories
{
    public class UserDetailRepository
    {
        private readonly DbConnectionFactory _dbFactory;

        public UserDetailRepository(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // Get user details by UserId
        public async Task<UserDetailModel?> GetByUserIdAsync(int userId)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.sp_UserDetails_CRUD", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@action", 'G');

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var cityIdOrdinal = reader.GetOrdinal("CityId");

                var model = new UserDetailModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                    Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                    Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                    //CityId = reader.IsDBNull(cityIdOrdinal) ? null : (int?)reader.GetInt32(cityIdOrdinal),
                    State = reader.IsDBNull(reader.GetOrdinal("State")) ? null : reader.GetString(reader.GetOrdinal("State")),
                    Country = reader.IsDBNull(reader.GetOrdinal("Country")) ? null : reader.GetString(reader.GetOrdinal("Country")),
                    PostalCode = reader.IsDBNull(reader.GetOrdinal("PostalCode")) ? null : reader.GetString(reader.GetOrdinal("PostalCode")),
                    DateOfBirth = reader.IsDBNull(reader.GetOrdinal("DateOfBirth")) ? null : reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                    Role = reader.GetString(reader.GetOrdinal("Role")),
                    CreatedAt = reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                };
                // Handle CityId separately
                if (!reader.IsDBNull(cityIdOrdinal))
                    model.CityId = reader.GetInt32(cityIdOrdinal);
                else
                    model.CityId = 0; // Default value

                return model;
            }

            return null;
        }

        // Get user with details (join both tables)
        public async Task<UserWithDetailsModel?> GetUserWithDetailsAsync(int userId)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.sp_GetUserWithDetails", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", userId);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var cityIdOrdinal = reader.GetOrdinal("CityId");

                var model = new UserWithDetailsModel
                {
                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    UserCreatedAt = reader.IsDBNull(reader.GetOrdinal("UserCreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UserCreatedAt")),
                    UserUpdatedAt = reader.IsDBNull(reader.GetOrdinal("UserUpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UserUpdatedAt")),

                    DetailId = reader.IsDBNull(reader.GetOrdinal("DetailId")) ? null : reader.GetInt32(reader.GetOrdinal("DetailId")),
                    Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                    Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),

                    //CityId = reader.IsDBNull(cityIdOrdinal) ? null : (int?)reader.GetInt32(cityIdOrdinal),
                    CityName = reader.IsDBNull(reader.GetOrdinal("CityName")) ? null : reader.GetString(reader.GetOrdinal("CityName")),
                    State = reader.IsDBNull(reader.GetOrdinal("State")) ? null : reader.GetString(reader.GetOrdinal("State")),
                    Country = reader.IsDBNull(reader.GetOrdinal("Country")) ? null : reader.GetString(reader.GetOrdinal("Country")),
                    PostalCode = reader.IsDBNull(reader.GetOrdinal("PostalCode")) ? null : reader.GetString(reader.GetOrdinal("PostalCode")),
                    DateOfBirth = reader.IsDBNull(reader.GetOrdinal("DateOfBirth")) ? null : reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                    Role = reader.IsDBNull(reader.GetOrdinal("Role")) ? "User" : reader.GetString(reader.GetOrdinal("Role")),
                    DetailCreatedAt = reader.IsDBNull(reader.GetOrdinal("DetailCreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("DetailCreatedAt")),
                    DetailUpdatedAt = reader.IsDBNull(reader.GetOrdinal("DetailUpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("DetailUpdatedAt"))
                };
                // Handle CityId separately
                if (!reader.IsDBNull(cityIdOrdinal))
                    model.CityId = reader.GetInt32(cityIdOrdinal);
                else
                    model.CityId = 0; // Default value

                return model;

            }

            return null;
        }

        // Create or Update user details (upsert operation)
        public async Task<int> UpsertAsync(UserDetailModel model)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            // First check if details exist
            var existing = await GetByUserIdAsync(model.UserId);

            using var cmd = new SqlCommand("dbo.sp_UserDetails_CRUD", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", model.UserId);
            cmd.Parameters.AddWithValue("@Phone", (object?)model.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)model.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CityId", (object?)model.CityId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@State", (object?)model.State ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Country", (object?)model.Country ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PostalCode", (object?)model.PostalCode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Role", model.Role ?? "User");

            // If exists, update; otherwise insert
            cmd.Parameters.AddWithValue("@action", existing == null ? 'I' : 'U');

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        // Delete user details
        public async Task<int> DeleteAsync(int userId)
        {
            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("dbo.sp_UserDetails_CRUD", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@action", 'D');

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        //Get cities list
        public async Task<List<CityModel>> GetCitiesAsync()
        {
            var cities = new List<CityModel>();

            using var conn = _dbFactory.CreateConnection();
            await ((SqlConnection)conn).OpenAsync();

            using var cmd = new SqlCommand("sp_Cities_GetAll", (SqlConnection)conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                cities.Add(new CityModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name"))
                });
            }
            return cities;
        }

    }
}