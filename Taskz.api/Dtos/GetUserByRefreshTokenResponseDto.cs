using Taskz.api.Services;
using Taskz.api.Services.Interfaces;

namespace Taskz.api.Dtos
{
    public class GetUserByRefreshTokenResponseDto()
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "customer";
        public string RefreshToken { get; set; } = string.Empty;
    }
}
