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
    public class UserService(TaskDbContext service, IConfiguration config) : IUserService
    {
        public async Task<UserResponseDto> LoginUserAsync(UserRequestDto user)
        {
            if(user == null) return null!;
            var userData = await service.Users.FirstOrDefaultAsync(u => u.Username == user.Username);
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
            if (await service.Users.AnyAsync(x => x.Username == user.Username)) return null!;
            var newUser = new User();

            newUser.Id = Guid.NewGuid();
            newUser.Username = user.Username;
            newUser.DisplayName = user.DisplayName ?? string.Empty;
            newUser.Email = user.Email ?? string.Empty;
            newUser.Contact = user.Contact ?? string.Empty;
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
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(30);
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
                new Claim(ClaimTypes.Name, userData.Username),
                new Claim(ClaimTypes.NameIdentifier, userData.Id.ToString()),
                new Claim(ClaimTypes.Email, userData.Email),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(5),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<GetUserByRefreshTokenResponseDto> GetUserByRefreshToken(string token)
        {
            var User = await service.Users.FirstOrDefaultAsync(x => x.RefreshToken == token);
            if (User == null || User.RefreshTokenExpiryTime < DateTime.UtcNow) return null!;
            GetUserByRefreshTokenResponseDto response = new GetUserByRefreshTokenResponseDto()
            {
                Id = User.Id,
                Username = User.Username,
                DisplayName = User.DisplayName,
                Email = User.Email,
                Contact = User.Contact,
                Role = User.Role
            };
            return response;
        }

        public async Task<GetUserByRefreshTokenResponseDto> UpdateUserAsync(UpdateUserDto updatedUser, Guid currentUserId)
        {
            if (updatedUser.Id != currentUserId) return null!; // Security check

            var user = await service.Users.FindAsync(updatedUser.Id);
            if (user == null) return null!;

            if (!string.IsNullOrEmpty(updatedUser.Username)) user.Username = updatedUser.Username;
            if (!string.IsNullOrEmpty(updatedUser.DisplayName)) user.DisplayName = updatedUser.DisplayName;
            if (!string.IsNullOrEmpty(updatedUser.Email)) user.Email = updatedUser.Email;
            if (!string.IsNullOrEmpty(updatedUser.Contact)) user.Contact = updatedUser.Contact;
            if (!string.IsNullOrEmpty(updatedUser.Password)) user.PassHash = new PasswordHasher<User>().HashPassword(user, updatedUser.Password);
            await service.SaveChangesAsync();

            return new GetUserByRefreshTokenResponseDto()
            {
                Id = user.Id,
                Username = user.Username,
                DisplayName = user.DisplayName,
                Email = user.Email,
                Contact = user.Contact,
                Role = user.Role,
            };
        }

        public async Task<UserResponseDto> RefreshTokensAsync(string refreshToken)
        {
            var user = await service.Users.FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);
            if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow) return null!;
            return await CreateUserResponse(user);
        }

    }
}
