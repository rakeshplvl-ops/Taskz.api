using System.ComponentModel.DataAnnotations;

namespace Taskz.api.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string PassHash { get; set; } = string.Empty;
        public string Role { get; set; } = "customer";
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public ICollection<TaskWork> Tasks { get; set; } = new List<TaskWork>();
    }
}
