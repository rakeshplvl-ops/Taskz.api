using System.ComponentModel.DataAnnotations;

namespace Taskz.api.Dtos
{
    public class UpdateUserDto
    {
        [Required]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
