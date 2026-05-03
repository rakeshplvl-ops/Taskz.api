using System.ComponentModel.DataAnnotations;

namespace Taskz.api.Dtos
{
    public class UserRequestDto
    {
        [Required]
        public string Username { get; set; }
        public string? DisplayName { get; set; }
        [Required]
        public string Password { get; set; }
        public string? Email { get; set; }
        public string? Contact { get; set; }
    }
}
