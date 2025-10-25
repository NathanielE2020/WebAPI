using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs;
using WebAPI.Interface;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Gets the list of all users
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns>The list of users</returns>

        //GET: api/User?pageNumber=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _userService.GetAllAsync(pageNumber, pageSize);
            return Ok(result);
        }

        //GET: api/users/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();

            return Ok(user);
        }

        //GET: api/users/by-email?email=test@example.com
        [HttpGet("by-email")]
        public async Task<IActionResult> GetUserByEmail([FromQuery] string email)
        {
            var user = await _userService.GetByEmailAsync(email);
            if (user == null) return NotFound();

            return Ok(user);
        }

        //POST: api/users
        [HttpPost]
        [Authorize(Roles = "Admin")] //Only admin can add users
        public async Task<IActionResult> CreateUser([FromBody] RegisterDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _userService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetUserById), new { id = created.Id }, created);

        }

        // PUT api/users/{id}
        [HttpPut("{id:guid}/update")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UserUpdateDTO dto)
        {
            var updated = await _userService.UpdateAsync(id, dto);
            if (updated == null) return NotFound("user not found");

            return Ok(updated);
        }

        //PUT api/users/{id}
        [HttpPut("{id}/password")]
        public async Task<IActionResult> ChangePassword(Guid id, ChangePasswordDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _userService.ChangePasswordAsync(id, dto.OldPassword, dto.NewPassword);
            return Ok("Password Changed successfully");
        }

        //POST: api/users/{id}
        [HttpPut("{id}/roles")]
        public async Task<IActionResult> SetRoles(Guid id, SetRoleDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _userService.SetRoleAsync(id, dto.Role);
            return Ok(new { Message = "Role updated successfully." });
        }

        [HttpPost("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(Guid id, ResetPasswordDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _userService.ResetPasswordAsync(id, dto.NewPassword);
            return Ok(new { Message = " Password reset successfully" });
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var deleted = await _userService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return Ok(deleted);
        }


    }
}
