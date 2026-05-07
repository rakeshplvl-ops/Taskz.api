using System.ComponentModel.DataAnnotations;

namespace Taskz.api.Dtos
{
    public class UpdateUserDto
    {
        [Required]
        public Guid Id { get; set; }

        public string? Username { get; set; }

        public string DisplayName { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Range(1000000000, 9999999999)]
        public string Contact { get; set; } = string.Empty;
    }
}
