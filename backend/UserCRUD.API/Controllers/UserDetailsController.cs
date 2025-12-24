using Microsoft.AspNetCore.Mvc;
using UserCRUD.API.Models;
using UserCRUD.API.Services;

namespace UserCRUD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserDetailsController : ControllerBase
    {
        private readonly UserDetailService _detailService;
        private readonly UserService _userService;

        public UserDetailsController(UserDetailService detailService, UserService userService)
        {
            _detailService = detailService;
            _userService = userService;
        }

        // GET: api/userdetails/5
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> Get(int userId)
        {
            try
            {
                var details = await _detailService.GetUserWithDetailsAsync(userId);
                if (details == null)
                {
                    // Return basic user info if no details exist
                    var user = await _userService.GetByIdAsync(userId);
                    if (user == null)
                    {
                        return NotFound(new { message = $"User with ID {userId} not found." });
                    }

                    return Ok(new UserWithDetailsModel
                    {
                        UserId = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        UserCreatedAt = user.CreatedAt,
                        UserUpdatedAt = user.UpdatedAt,
                        Role = "User" // Default role
                    });
                }

                return Ok(details);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // POST: api/userdetails
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserDetailModel model)
        {
            try
            {
                // Validate model
                if (!_detailService.ValidateUserDetail(model, out var errorMessage))
                {
                    return BadRequest(new { message = errorMessage });
                }

                var result = await _detailService.UpsertAsync(model);
                return CreatedAtAction(nameof(Get), new { userId = model.UserId }, new { id = result });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // PUT: api/userdetails/5
        [HttpPut("{userId:int}")]
        public async Task<IActionResult> Update(int userId, [FromBody] UserDetailModel model)
        {
            try
            {
                // Ensure userId in URL matches model
                if (userId != model.UserId)
                {
                    return BadRequest(new { message = "User ID in URL does not match model." });
                }

                // Validate model
                if (!_detailService.ValidateUserDetail(model, out var errorMessage))
                {
                    return BadRequest(new { message = errorMessage });
                }

                var result = await _detailService.UpsertAsync(model);
                return Ok(new { id = result });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // DELETE: api/userdetails/5
        [HttpDelete("{userId:int}")]
        public async Task<IActionResult> Delete(int userId)
        {
            try
            {
                var result = await _detailService.DeleteAsync(userId);
                return Ok(new { id = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        //GET: cities
        [HttpGet("cities")]
        public async Task<IActionResult> GetCities()
        {
            try
            {
                var cities = await _detailService.GetCitiesAsync();

                if (cities == null || cities.Count == 0)
                {
                    return Ok(GetFallbackCities());
                }
                return Ok(cities);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching cities: {ex.Message}");

                //returen fallback cities
                return Ok(GetFallbackCities());
            }
        }

        private List<CityModel> GetFallbackCities()
        {
            return new List<CityModel>
            {
                new CityModel { Id = 1, Name = "Colombo" },
                new CityModel { Id = 2, Name = "Gampaha" },
                new CityModel { Id = 3, Name = "Kalutara" }
            };
        }
    }
}
