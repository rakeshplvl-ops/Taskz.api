namespace Taskz.api.Dtos
{
    public class RegisterDto
    {
        public required string UserName { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}
