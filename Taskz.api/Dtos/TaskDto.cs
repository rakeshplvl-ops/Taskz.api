using System.ComponentModel.DataAnnotations;

namespace Taskz.api.Dtos
{
    public class TaskDto
    {
        [Key]
        public int TaskNUmber { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;
        public bool TaskStatus { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
