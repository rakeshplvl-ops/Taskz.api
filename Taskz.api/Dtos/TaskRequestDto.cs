using System.ComponentModel.DataAnnotations;

namespace Taskz.api.Dtos
{
    public class TaskRequestDto
    {
        [Required]
        public string TaskName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ShortDescription { get; set; } = string.Empty;

        [Required]
        public string LongDescription { get; set; } = string.Empty;

        [Required]
        public bool TaskStatus { get; set; }

        [Required]
        [Range(typeof(DateOnly), "2020-01-01", "2100-01-01")]

        public DateOnly StartDate { get; set; }

        [Required]
        [Range(typeof(DateOnly), "2020-01-01", "2100-01-01")]
        public DateOnly EndDate { get; set; }
    }
}
