using System.ComponentModel.DataAnnotations;

namespace Taskz.api.Dtos
{
    public class RefreshRequest
    {
        [Required]
        public string RefreshToken { get; set; }
    }
}
