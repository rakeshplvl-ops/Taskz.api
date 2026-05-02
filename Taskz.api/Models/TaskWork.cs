using System.ComponentModel.DataAnnotations;

namespace Taskz.api.Models
{
    public class TaskWork
    {
        [Key]
        public Guid Id { get; set; }
        public int TaskNumber { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string LongDescription { get; set; }= string.Empty;
        public bool TaskStatus { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid UserId { get; set; }
        public User? User { get; set; }
    }
}
