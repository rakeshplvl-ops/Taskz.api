using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Taskz.api.Dtos;
using Taskz.api.Services.Interfaces;

namespace Taskz.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService _userService, IMapper _mapper, ILogger<UserController> _logger) : ControllerBase
    {
        [HttpPost("register")] 
        public async Task<IActionResult> Register(UserRequestDto userDto)
        {
            if (userDto is null) return BadRequest("User cannot be null");

            var newUSer = await _userService.RegisterUserAsync(userDto);

            if (newUSer == null) return BadRequest("User with the name already exists ..!");

            var userResponse = _mapper.Map<RegisterDto>(newUSer);

            return Ok(userResponse);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserRequestDto userDto)
        {
            _logger.LogInformation("Logging in user: username: {Username}", userDto.Username);
            if (userDto is null) return BadRequest("User cannot be null");
            var userResponse = await _userService.LoginUserAsync(userDto);

            if (userResponse is null) return Unauthorized("Unknown Credentials");

            return Ok(userResponse);
        }

        [HttpPost("get-user")] 
        public async Task<IActionResult> GetUserByRefreshToken([FromBody]string token)
        {
            var user = await _userService.GetUserByRefreshToken(token);
            if (user is null) return BadRequest("Bad request, login again ..!");
            return Ok(user);
        }

        [Authorize]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto updatedUser)
        {
            if (updatedUser is null) return BadRequest("Invalid user data");

            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var currentUserId))
            {
                return Unauthorized();
            }

            var result = await _userService.UpdateUserAsync(updatedUser, currentUserId);
            if (result is null) return NotFound("User not found or unauthorized");

            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshRequest request)
        {
            var result = await _userService.RefreshTokensAsync(request.RefreshToken);
            if (result is null) return BadRequest("Bad request, login again ..!");
            return Ok(result);
        }
    }
}
