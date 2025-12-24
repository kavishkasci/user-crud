using UserCRUD.API.Models;
using UserCRUD.API.Repositories;
using UserCRUD.API.Utils;

namespace UserCRUD.API.Services
{
	public class UserService
	{
		private readonly UserRepository _repo;
		public UserService(UserRepository repo)
		{
			_repo = repo;
		}

		public Task<IEnumerable<UserModel>> GetAllAsync() => _repo.GetAllAsync();

		public Task<UserModel?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

		public async Task<int> CreateAsync(UserModel model)
		{
			var (hash, salt) = PasswordHasher.HashPassword(model.Password ?? "");
			return await _repo.CreateAsync(model.Name, model.Email, hash, salt);
		}

		public async Task<int> UpdateAsync(int id, UserModel model)
		{
			var (hash, salt) = PasswordHasher.HashPassword(model.Password ?? "");
			return await _repo.UpdateAsync(id, model.Name, model.Email, hash, salt);
		}

		public Task<int> DeleteAsync(int id) => _repo.DeleteAsync(id);
	}
}
