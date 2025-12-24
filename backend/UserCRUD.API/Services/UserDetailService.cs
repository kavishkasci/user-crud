using UserCRUD.API.Models;
using UserCRUD.API.Repositories;

namespace UserCRUD.API.Services
{
    public class UserDetailService
    {
        private readonly UserDetailRepository _detailRepo;
        private readonly UserRepository _userRepo;

        public UserDetailService(UserDetailRepository detailRepo, UserRepository userRepo)
        {
            _detailRepo = detailRepo;
            _userRepo = userRepo;
        }

        // Get user details by UserId
        public async Task<UserDetailModel?> GetByUserIdAsync(int userId)
        {
            return await _detailRepo.GetByUserIdAsync(userId);
        }

        // Get combined user with details
        public async Task<UserWithDetailsModel?> GetUserWithDetailsAsync(int userId)
        {
            return await _detailRepo.GetUserWithDetailsAsync(userId);
        }

        // Create or Update user details
        public async Task<int> UpsertAsync(UserDetailModel model)
        {
            // Verify user exists
            var user = await _userRepo.GetByIdAsync(model.UserId);
            if (user == null)
            {
                throw new ArgumentException($"User with ID {model.UserId} does not exist.");
            }

            return await _detailRepo.UpsertAsync(model);
        }

        // Delete user details
        public async Task<int> DeleteAsync(int userId)
        {
            return await _detailRepo.DeleteAsync(userId);
        }

        // Validate user details model
        public bool ValidateUserDetail(UserDetailModel model, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Validate phone format if provided
            if (!string.IsNullOrEmpty(model.Phone) && model.Phone.Length < 10)
            {
                errorMessage = "Phone number must be at least 10 digits.";
                return false;
            }

            // Validate postal code format if provided
            if (!string.IsNullOrEmpty(model.PostalCode) && model.PostalCode.Length < 3)
            {
                errorMessage = "Postal code must be at least 3 characters.";
                return false;
            }

            // Validate date of birth if provided
            if (model.DateOfBirth.HasValue && model.DateOfBirth.Value > DateTime.Now)
            {
                errorMessage = "Date of birth cannot be in the future.";
                return false;
            }

            return true;
        }

        public async Task<List<CityModel>> GetCitiesAsync()
        {
            return await _detailRepo.GetCitiesAsync();
        }
    }
}