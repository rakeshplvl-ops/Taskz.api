using System.Threading.Tasks;
using Taskz.api.Dtos;
using Taskz.api.Models;
using Taskz.api.Services.Interfaces;

namespace Taskz.api.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> RegisterUserAsync(UserRequestDto user);
        Task<UserResponseDto> LoginUserAsync(UserRequestDto user);
        Task<string> GenerateRefreshToken(User user);
        Task<GetUserByRefreshTokenResponseDto> GetUserByRefreshToken(string token);
        Task<GetUserByRefreshTokenResponseDto> UpdateUserAsync(UpdateUserDto updatedUser);
        Task<UserResponseDto> RefreshTokensAsync(string refreshToken);

    }
}
