namespace UserCRUD.API.Models
{
    public class UserDetailModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        //public string? City { get; set; }
        public int CityId { get; set; } //for storing id in userdetail table instead of name
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Role { get; set; } = "User";
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation property for city name (optional, for convenience)
        public string? CityName { get; set; }
    }

    // Combined model for user with details
    public class UserWithDetailsModel
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? UserCreatedAt { get; set; }
        public DateTime? UserUpdatedAt { get; set; }

        public int? DetailId { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int? CityId { get; set; } //changed from city to cityid
        public string? CityName { get; set; } // for displaying city name
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Role { get; set; } = "User";
        public DateTime? DetailCreatedAt { get; set; }
        public DateTime? DetailUpdatedAt { get; set; }
    }

    public class CityModel 
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}