using Microsoft.AspNetCore.Mvc;
using UserCRUD.API.Models;
using UserCRUD.API.Services;

namespace UserCRUD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                // Basic validation
                if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                {
                    return BadRequest(new LoginResponse
                    {
                        Success = false,
                        Message = "Username and password are required"
                    });
                }

                var result = await _authService.AuthenticateAsync(request);

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return Ok(result); // Return 200 with success=false for frontend handling
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new LoginResponse
                {
                    Success = false,
                    Message = $"Internal server error: {ex.Message}"
                });
            }
        }

        //[HttpPost("validate")]
        //public IActionResult ValidateToken([FromBody] TokenValidationRequest request)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(request.Token))
        //        {
        //            return BadRequest(new { valid = false, message = "Token is required" });
        //        }

        //        var isValid = _authService.ValidateToken(request.Token);

        //        return Ok(new { valid = isValid });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { valid = false, message = ex.Message });
        //    }
        //}
    }

    //public class TokenValidationRequest
    //{
    //    public string Token { get; set; } = string.Empty;
    //}
}