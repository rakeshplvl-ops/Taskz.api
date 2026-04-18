using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Taskz.api.Data;
using Taskz.api.Dtos;
using Taskz.api.Models;
using Taskz.api.Services.Interfaces;

namespace Taskz.api.Services
{
    public class UserService(DataService service, IConfiguration config) : IUserService
    {
        public async Task<UserResponseDto> LoginUserAsync(UserRequestDto user)
        {
            if(user == null) return null!;
            var userData = await service.Users.FirstOrDefaultAsync(u => u.Name == user.Username);
            if (userData != null)
            {
                var passhashResult = new PasswordHasher<User>().VerifyHashedPassword(userData, userData.PassHash, user.Password);
                if(passhashResult == PasswordVerificationResult.Success)
                {
                    return await CreateUserResponse(userData);
                }
            }
            return null!;
        }

        public async Task<User> RegisterUserAsync(UserRequestDto user)
        {
            if (await service.Users.AnyAsync(x => x.Name == user.Username)) return null!;
            var newUser = new User();

            newUser.Name = user.Username;
            newUser.PassHash = new PasswordHasher<User>().HashPassword(newUser, user.Password);
            await service.Users.AddAsync(newUser);
            await service.SaveChangesAsync();

            return newUser;
        }

        private async Task<UserResponseDto> CreateUserResponse(User userData)
        {
            return new UserResponseDto
            {
                AccessToken = GenerateAccessToken(userData),
                RefreshToken = await GenerateRefreshToken(userData),
            };
        }

        public async Task<string> GenerateRefreshToken(User user)
        {
            var RefreshToken = GenerateRefreshTokenNumber(user);

            user.RefreshToken = RefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(50);
            await service.SaveChangesAsync();
            return RefreshToken;
        }

        private string GenerateRefreshTokenNumber(User user)
        {
            var randomNum = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNum);
            return Convert.ToBase64String(randomNum);
        }

        private string GenerateAccessToken(User userData)
        {
            var secret = config["Jwt:Key"];
            var issuer = config["Jwt:Issuer"];
            var audience = config["Jwt:Audience"];
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, userData.Name),
                new Claim(ClaimTypes.NameIdentifier, userData.Id.ToString()),
                new Claim(ClaimTypes.Email, userData.Email),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<GetUserByRefreshTokenResponseDto> GetUserByRefreshToken(string token)
        {
            var User = await service.Users.FirstOrDefaultAsync(x => x.RefreshToken == token);
            if (User == null) return null!;
            GetUserByRefreshTokenResponseDto response = new GetUserByRefreshTokenResponseDto()
            {
                RefreshToken = await GenerateRefreshToken(User),
                Id = User.Id,
                Name = User.Name,
                Email = User.Email,
                Role = User.Role
            };
            return response;
        }

    }
}
