using Microsoft.AspNetCore.Mvc;
using UserCRUD.API.Models;
using UserCRUD.API.Services;

namespace UserCRUD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _service;
        public UsersController(UserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _service.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var user = await _service.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password)) return BadRequest("Password required");
            var newId = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(Get), new { id = newId }, new { id = newId });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserModel model)
        {
            var updatedId = await _service.UpdateAsync(id, model);
            return Ok(new { id = updatedId });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deletedId = await _service.DeleteAsync(id);
            return Ok(new { id = deletedId });
        }
    }
}
