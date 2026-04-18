using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Taskz.api.Dtos;
using Taskz.api.Models;
using Taskz.api.Services.Interfaces;

namespace Taskz.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService _userService, IMapper _mapper) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRequestDto userDto)
        {
            if (userDto is null || string.IsNullOrEmpty(userDto.Username) || string.IsNullOrEmpty(userDto.Password)) return BadRequest("User cannot be null");

            var newUSer = await _userService.RegisterUserAsync(userDto);

            if (newUSer == null) return BadRequest("User with the name already exists ..!");

            var userResponse = _mapper.Map<RegisterDto>(newUSer);

            return Ok(userResponse);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserRequestDto userDto)
        {
            if (userDto is null) return BadRequest("User cannot be null");
            var userResponse = await _userService.LoginUserAsync(userDto);

            if (userResponse is null) return Unauthorized("Unknown Credentials");

            return Ok(userResponse);
        }

        [HttpGet("get-user/{token}")] 
        public async Task<IActionResult> GetUserByRefreshToken(string token)
        {
            var user = await _userService.GetUserByRefreshToken(token);
            if (user is null) return BadRequest("User cannot be null");
            return Ok(user);
        }
    }
}
