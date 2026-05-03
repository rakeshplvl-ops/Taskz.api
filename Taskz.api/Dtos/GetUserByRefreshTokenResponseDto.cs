using Taskz.api.Services;
using Taskz.api.Services.Interfaces;

namespace Taskz.api.Dtos
{
    public class GetUserByRefreshTokenResponseDto()
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Role { get; set; } = "customer";
    }
}
