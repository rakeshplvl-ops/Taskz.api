namespace Taskz.api.Dtos
{
    public class RegisterDto
    {
        public required string Username { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
